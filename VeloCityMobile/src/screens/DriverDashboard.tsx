import React, { useEffect, useState, useRef } from 'react';
import { View, Text, ScrollView, TouchableOpacity, Alert, Pressable, Modal, ActivityIndicator, } from 'react-native';
import {SafeAreaView} from 'react-native-safe-area-context';
import { useAuthStore } from '../store/useAuthStore';
import {styles} from '../styles/screens/DriverDashboard.styles';
import apiService from '../api/apiService';
import { Vehicle } from '../types';
import { useCameraPermission} from 'react-native-vision-camera';
import { Camera as CameraKitCamera } from 'react-native-camera-kit';
import DriverTripsPanel from '../components/DriverTripsPanel';

const DriverDashboard = ({ navigation }: any) => {
  const { user } = useAuthStore();
  const [isDriving, setIsDriving] = useState(false);
  const { hasPermission, requestPermission } = useCameraPermission();
  const [isScannerOpen, setIsScannerOpen] = useState(false);
  const [vehicles, setVehicles] = useState<Vehicle[]>([]);
  const [selectedVehicleId, setSelectedVehicleId] = useState<number | null>(null);
  const [vehicleDropdownOpen, setVehicleDropdownOpen] = useState(false);

  const isProcessingQr = useRef(false);

  const scannerSession = useRef(0);

  const [isVerifying, setIsVerifying] =
    useState(false);

  const [scanResult, setScanResult] = useState<{
    isValid: boolean;
    title: string;
    message: string;
  } | null>(null);

  useEffect(() => {
    const fetchVehicles = async () => {
      try {
        const response = await apiService.getVehicles();
        setVehicles(response ?? []);
      } catch (error) {
        console.error('Błąd pobierania pojazdów:', error);
        Alert.alert('Błąd', 'Nie udało się pobrać listy pojazdów.');
      }
    };

    fetchVehicles();
  }, []);

    // Funkcja przełączająca stan kursu
    const handleToggleRoute = () => {
      setIsDriving(!isDriving);
    };

  const handleVerifyTicket = async () => {
    try {
      if (!hasPermission) {
        const granted = await requestPermission();

        if (!granted) {
          Alert.alert(
            'Brak dostępu do aparatu',
            'Zezwól aplikacji na korzystanie z aparatu.',
          );

          return;
        }
      }

      scannerSession.current++;
      isProcessingQr.current = false;

      setScanResult(null);
      setIsVerifying(false);
      setIsScannerOpen(true);

    } catch (error) {
      Alert.alert(
        'Błąd',
        'Nie udało się uruchomić aparatu.',
      );
    }
  };

  const closeScanner = () => {
    scannerSession.current++;
    isProcessingQr.current = true;

    setIsScannerOpen(false);
    setScanResult(null);
    setIsVerifying(false);
  };

  const scanAgain = () => {
    scannerSession.current++;
    isProcessingQr.current = false;

    setScanResult(null);
    setIsVerifying(false);
  };

  const handleReadQr = async (qrValue: string) => {
    if (
      !qrValue ||
      !isScannerOpen ||
      isProcessingQr.current
    ) {
      return;
    }

    isProcessingQr.current = true;

    const session = scannerSession.current;

    setIsVerifying(true);

    try {
      const result =
        await apiService.verifyTicketQr(qrValue);

      if (session !== scannerSession.current) {
        return;
      }

      if (result.isValid) {
        setScanResult({
          isValid: true,
          title: 'Bilet ważny',

          message:
            `Numer biletu: ${result.ticketId}\n\n` +

            `Ważny od: ${
              result.validFrom
                ? new Date(result.validFrom)
                    .toLocaleString('pl-PL')
                : 'Brak danych'
            }\n` +

            `Ważny do: ${
              result.validTo
                ? new Date(result.validTo)
                    .toLocaleString('pl-PL')
                : 'Brak danych'
            }`,
        });

      } else {
        const messages: Record<string, string> = {
          InvalidQr:
            'Nieprawidłowy lub wygasły kod QR.',

          NotFound:
            'Nie znaleziono biletu.',

          NotActivated:
            'Bilet nie został aktywowany.',

          Expired:
            'Okres ważności biletu zakończył się.',

          TripCancelled:
            'Realizacja kursu została anulowana.',

          Refunded:
            'Środki za bilet zostały zwrócone.',
        };

        setScanResult({
          isValid: false,
          title: 'Bilet nieważny',

          message:
            messages[result.status] ??
            'Nie można potwierdzić ważności biletu.',
        });
      }

    } catch (error) {
      if (session !== scannerSession.current) {
        return;
      }

      setScanResult({
        isValid: false,
        title: 'Błąd weryfikacji',
        message: 'Nie udało się zweryfikować biletu.',
      });

    } finally {
      if (session === scannerSession.current) {
        setIsVerifying(false);
      }
    }
  };

  const selectedVehicle = vehicles.find(
    vehicle => vehicle.id === selectedVehicleId,
  );

  return (
    <SafeAreaView style={styles.container} edges={['top', 'left', 'right']}>
      <ScrollView contentContainerStyle={styles.padding} showsVerticalScrollIndicator={false}>
        
        
        {/* --- NAGŁÓWEK --- */}
        <View style={styles.header}>
          <Text style={styles.roleBadge}>KIEROWCA 🚌</Text>
          <Text style={styles.welcomeText}>Cześć, {user?.name || 'Kierowco'}</Text>
        </View>

        <DriverTripsPanel />
        
        {/* --- SZYBKIE INFORMACJE O ZMIANIE --- */}

        {/* --- KONTROLA BILETÓW --- */}
        <View style={styles.ticketVerificationCard}>
          <Text style={styles.cardLabel}>
            KONTROLA BILETÓW
          </Text>

          <Text style={styles.verificationTitle}>
            Weryfikacja biletu
          </Text>

          <Text style={styles.verificationDescription}>
            Zeskanuj kod QR pasażera, aby sprawdzić
            ważność biletu.
          </Text>

          <TouchableOpacity
            style={styles.verifyButton}
            onPress={handleVerifyTicket}
          >
            <Text style={styles.buttonText}>
              📷 Sprawdź bilet
            </Text>
          </TouchableOpacity>
        </View>

      </ScrollView>

      <Modal
        visible={isScannerOpen}
        transparent={true}
        animationType="fade"
        onRequestClose={closeScanner}
        statusBarTranslucent={true}>

        <View style={styles.modalOverlay}>

          <View style={styles.scannerModal}>

            <View style={styles.modalHeader}>

              <Text style={styles.modalTitle}>
                Skaner biletów QR
              </Text>

              <TouchableOpacity
                onPress={closeScanner}
                accessibilityLabel="Zamknij skaner">

                <Text style={styles.modalClose}>
                  ✕
                </Text>

              </TouchableOpacity>

            </View>

            {isScannerOpen &&
              !isVerifying &&
              !scanResult && (
                <>

                  <Text style={styles.scannerDescription}>
                    Umieść kod QR pasażera w ramce aparatu.
                  </Text>

                  <View style={styles.cameraContainer}>

                    <CameraKitCamera
                      style={styles.cameraPreview}
                      scanBarcode={true}
                      onReadCode={event => {
                        void handleReadQr(
                          event.nativeEvent.codeStringValue,
                        );
                      }}
                    />

                    <View
                      pointerEvents="none"
                      style={styles.scanFrame}
                    />

                  </View>

                </>
            )}

            {isVerifying && (
              <View style={styles.verificationLoading}>

                <ActivityIndicator
                  size="large"
                  color="#346699"
                />

                <Text style={styles.scannerDescription}>
                  Weryfikowanie biletu...
                </Text>

              </View>
            )}

            {scanResult && (
              <>

                <View
                  style={[
                    styles.resultContainer,

                    {
                      backgroundColor: scanResult.isValid
                        ? '#DCFCE7'
                        : '#FEE2E2',
                    },
                  ]}>

                  <Text
                    style={[
                      styles.resultIcon,

                      {
                        color: scanResult.isValid
                          ? '#16A34A'
                          : '#DC2626',
                      },
                    ]}>

                    {scanResult.isValid ? '✓' : '✕'}

                  </Text>

                  <Text style={styles.resultTitle}>
                    {scanResult.title}
                  </Text>

                  <Text style={styles.resultMessage}>
                    {scanResult.message}
                  </Text>

                </View>

                <TouchableOpacity
                  style={styles.verifyButton}
                  onPress={scanAgain}>

                  <Text style={styles.buttonText}>
                    Skanuj kolejny bilet
                  </Text>

                </TouchableOpacity>

              </>
            )}

            <TouchableOpacity
              style={styles.closeScannerButton}
              onPress={closeScanner}>

              <Text style={styles.buttonText}>
                Zamknij aparat
              </Text>

            </TouchableOpacity>

          </View>

        </View>

      </Modal>

    </SafeAreaView>
  );
};



export default DriverDashboard;
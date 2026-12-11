import React, { useEffect, useState, useRef } from 'react';
import { View, Text, StyleSheet, SafeAreaView, ScrollView, TouchableOpacity, Alert, Pressable, Modal, ActivityIndicator, } from 'react-native';
import { useAuthStore } from '../store/useAuthStore';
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
        console.log('POJAZDY Z API:', JSON.stringify(response, null, 2));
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
    <SafeAreaView style={styles.container}>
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

const styles = StyleSheet.create({
  container: { 
    flex: 1, 
    backgroundColor: '#F5F7FA' 
  },
  padding: { 
    padding: 20 
  },
  header: { 
    marginBottom: 16, 
    marginTop: 10 
  },
  roleBadge: { 
    color: '#E67E22', 
    fontWeight: 'bold', 
    fontSize: 12, 
    letterSpacing: 1 
  },
  welcomeText: { 
    fontSize: 26, 
    fontWeight: 'bold', 
    color: '#1A1C1E',
    marginTop: 4
  },
  statusBanner: {
    backgroundColor: '#FFF',
    borderRadius: 10,
    padding: 12,
    flexDirection: 'row',
    alignItems: 'center',
    marginBottom: 20,
    borderWidth: 1,
    borderColor: '#E0E0E0',
  },
  statusDot: {
    width: 10,
    height: 10,
    borderRadius: 5,
    marginRight: 10,
  },
  statusText: {
    fontSize: 13,
    fontWeight: 'bold',
    color: '#1A1C1E',
  },
  routeCard: {
    backgroundColor: '#FFF',
    borderRadius: 16,
    padding: 20,
    elevation: 3,
    shadowColor: '#000',
    shadowOffset: { width: 0, height: 2 },
    shadowOpacity: 0.05,
    shadowRadius: 6,
    marginBottom: 24,
  },
  cardLabel: {
    fontSize: 11,
    color: '#8E9297',
    fontWeight: 'bold',
    letterSpacing: 0.5,
  },
  lineText: {
    fontSize: 32,
    fontWeight: '900',
    color: '#346699',
    marginTop: 4,
  },
  routeRow: {
    flexDirection: 'row',
    alignItems: 'center',
    marginTop: 10,
    marginBottom: 16,
  },
  stationText: {
    fontSize: 16,
    fontWeight: '600',
    color: '#1A1C1E',
  },
  arrowText: {
    marginHorizontal: 10,
    color: '#8E9297',
    fontSize: 16,
  },
  divider: {
    height: 1,
    backgroundColor: '#EEF0F2',
    marginBottom: 16,
  },
  infoRow: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    marginBottom: 8,
  },
  infoLabel: {
    color: '#666',
    fontSize: 14,
  },
  infoValue: {
    fontWeight: '600',
    color: '#1A1C1E',
    fontSize: 14,
  },
  actionButton: {
    width: '100%',
    padding: 18,
    borderRadius: 14,
    alignItems: 'center',
    justifyContent: 'center',
    elevation: 2,
    shadowColor: '#000',
    shadowOffset: { width: 0, height: 2 },
    shadowOpacity: 0.1,
    shadowRadius: 4,
    marginBottom: 24,
  },
  buttonStart: {
    backgroundColor: '#2ECC71',
  },
  buttonStop: {
    backgroundColor: '#E74C3C',
  },
  buttonText: {
    color: '#FFF',
    fontSize: 18,
    fontWeight: 'bold',
  },
  shiftSummary: {
    backgroundColor: '#EAEDF1',
    borderRadius: 12,
    padding: 16,
  },
  summaryTitle: {
    fontSize: 14,
    fontWeight: 'bold',
    color: '#1A1C1E',
    marginBottom: 12,
  },
  summaryRow: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    marginBottom: 6,
  },
  summaryLabel: {
    fontSize: 13,
    color: '#555',
  },
  summaryValue: {
    fontSize: 13,
    fontWeight: 'bold',
    color: '#1A1C1E',
  },
  ticketVerificationCard: {
    backgroundColor: '#FFF',
    borderRadius: 16,
    padding: 20,
    marginBottom: 24,
    elevation: 3,
  },
  verificationTitle: {
    fontSize: 20,
    fontWeight: 'bold',
    color: '#1A1C1E',
    marginTop: 8,
    marginBottom: 8,
  },
  verificationDescription: {
    fontSize: 14,
    color: '#666',
    lineHeight: 21,
    marginBottom: 16,
  },
  verifyButton: {
    backgroundColor: '#346699',
    padding: 16,
    borderRadius: 12,
    alignItems: 'center',
  },
  scannerContainer: {
  backgroundColor: '#FFF',
  borderRadius: 16,
  padding: 16,
  marginBottom: 24,
  },
  cameraPreview: {
    width: '100%',
    height: '100%',
  },
  closeScannerButton: {
    backgroundColor: '#E74C3C',
    padding: 16,
    borderRadius: 12,
    alignItems: 'center',
    marginTop: 16,
  },
  modalOverlay: {
    flex: 1,
    backgroundColor: 'rgba(0, 0, 0, 0.65)',
    justifyContent: 'center',
    padding: 20,
  },

  scannerModal: {
    backgroundColor: '#FFFFFF',
    borderRadius: 20,
    padding: 20,
    width: '100%',
    maxWidth: 450,
    alignSelf: 'center',
  },

  modalHeader: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    alignItems: 'center',
    marginBottom: 16,
  },

  modalTitle: {
    fontSize: 20,
    fontWeight: '700',
    color: '#1A1C1E',
  },

  modalClose: {
    fontSize: 24,
    color: '#64748B',
    padding: 4,
  },

  scannerDescription: {
    fontSize: 14,
    color: '#64748B',
    textAlign: 'center',
    marginBottom: 16,
  },

  cameraContainer: {
    height: 300,
    borderRadius: 12,
    overflow: 'hidden',
    justifyContent: 'center',
    alignItems: 'center',
    backgroundColor: '#000000',
  },

  scanFrame: {
    position: 'absolute',
    width: '65%',
    aspectRatio: 1,
    borderWidth: 3,
    borderColor: '#FFFFFF',
    borderRadius: 16,
  },

  verificationLoading: {
    paddingVertical: 40,
    gap: 20,
    alignItems: 'center',
  },

  resultContainer: {
    padding: 20,
    borderRadius: 12,
    marginBottom: 16,
    alignItems: 'center',
  },

  resultIcon: {
    fontSize: 48,
    fontWeight: '700',
  },

  resultTitle: {
    fontSize: 22,
    fontWeight: '700',
    color: '#1A1C1E',
    marginVertical: 12,
  },

  resultMessage: {
    fontSize: 14,
    color: '#334155',
    textAlign: 'center',
    lineHeight: 22,
  },
});

export default DriverDashboard;
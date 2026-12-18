import React, { useState, useEffect } from 'react';
import Logo from '../assets/logo.png';
import { View, Text, TouchableOpacity, ScrollView, Image, ActivityIndicator, Modal, Alert,} from 'react-native';
import {styles} from '../styles/screens/PassengerDashboard.styles';
import { useIsFocused } from '@react-navigation/native';
import { SafeAreaView } from 'react-native-safe-area-context';
import { useAuthStore } from '../store/useAuthStore';
import apiService from '../api/apiService';
import { TicketDto } from '../types/ticket';
import { NativeStackNavigationProp } from '@react-navigation/native-stack';
import { RootStackParamList } from '../navigation/types';
import { Vehicle } from '../types';
import QRCode from 'react-native-qrcode-svg';
import TicketConnectionDetails from '../components/TicketConnectionDetails';

interface PassengerDashboardProps {
  navigation: NativeStackNavigationProp<RootStackParamList>; 
}

const PassengerDashboard = ({ navigation }: PassengerDashboardProps) => {
  const { user } = useAuthStore();
  const [balance, setBalance] = useState<string>('—');
  const [activeTicket, setActiveTicket] = useState<TicketDto[]>([]);
  const [isLoading, setIsLoading] = useState<boolean>(false);
  const [vehicles, setVehicles] = useState<Vehicle[]>([]);
  const [purchasedTickets, setPurchasedTickets] = useState<TicketDto[]>([]);
  const [selectedTicketId, setSelectedTicketId] = useState<number | null>(null);
  const [selectedVehicleId, setSelectedVehicleId] = useState<number | null>(null);
  const [showVehiclePicker, setShowVehiclePicker] = useState(false);
  const [isActivating, setIsActivating] = useState(false);
  const [qrTokens, setQrTokens] = useState<Record<number, string>>({});

  const [ticketRefresh, setTicketRefresh] = useState(0);

  type LoadState = 'loading' | 'ready' | 'error';

  const [historyState, setHistoryState] =
    useState<LoadState>('loading');

  const [activeState, setActiveState] =
    useState<LoadState>('loading');

  const historyFailed = historyState === 'error';
  const activeFailed = activeState === 'error';

  const [vehiclesFailed, setVehiclesFailed] = useState(false);
  const [loadingVehicles, setLoadingVehicles] = useState(false);

  const isFocused = useIsFocused();

  useEffect(() => {
    if (!isFocused) return;

    let cancelled = false;

    setIsLoading(true);

    apiService.getBalance()
      .then(({balance: amount}) => {
        if (!cancelled) {
          setBalance(Number(amount).toFixed(2));
        }
      })
      .catch(() => {
        if (!cancelled) {
          setBalance('—');
        }
      })
      .finally(() => {
        if (!cancelled) {
          setIsLoading(false);
        }
      });

    return () => {
      cancelled = true;
    };
  }, [isFocused]);

  useEffect(() => {
    if (!isFocused || !showVehiclePicker) return;

    let cancelled = false;

    setLoadingVehicles(true);
    setVehiclesFailed(false);
    setSelectedVehicleId(null);
    setVehicles([]);

    apiService.getVehicles()
      .then(items => {
        if (!cancelled) {
          setVehicles(items);
        }
      })
      .catch(() => {
        if (!cancelled) {
          setVehiclesFailed(true);
        }
      })
      .finally(() => {
        if (!cancelled) {
          setLoadingVehicles(false);
        }
      });

    return () => {
      cancelled = true;
    };
  }, [isFocused, showVehiclePicker]);

  useEffect(() => {
    if (!isFocused) return;

    let cancelled = false;

    setHistoryState('loading');
    setActiveState('loading');

    apiService.getActiveTicket()
      .then(items => {
        if (cancelled) return;

        setActiveTicket(items);
        setActiveState('ready');
      })
      .catch(() => {
        if (!cancelled) {
          setActiveState('error');
        }
      });

    apiService.getTicketHistory(1, 100)
      .then(({items}) => {
        if (cancelled) return;

        setPurchasedTickets(
          items.filter(ticket =>
            !ticket.isValidated &&
            !ticket.isExpired &&
            !ticket.isTripCancelled &&
            !ticket.isRefunded
          )
        );

        setHistoryState('ready');
      })
      .catch(() => {
        if (cancelled) return;

        setPurchasedTickets([]);
        setHistoryState('error');
      });

    return () => {
      cancelled = true;
    };
  }, [isFocused, ticketRefresh]);

  useEffect(() => {
    if (!isFocused || !activeTicket.length) return;

    const expiresAt = (ticket: TicketDto) =>
      ticket.validTo
        ? Date.parse(ticket.validTo)
        : 0;

    const nextExpiry = Math.min(
      ...activeTicket.map(expiresAt)
    );

    const timer = setTimeout(() => {
      const now = Date.now();

      setActiveTicket(items =>
        items.filter(ticket => expiresAt(ticket) > now)
      );
    }, Math.min(
      2147483647,
      Math.max(0, nextExpiry - Date.now())
    ));

    return () => clearTimeout(timer);
  }, [isFocused, activeTicket]);

  useEffect(() => {
    if (!isFocused || activeTicket.length === 0) {
      setQrTokens({});
      return;
    }

    let cancelled = false;

    const refreshQrTokens = async () => {
      const now = Date.now();

      const validTickets = activeTicket.filter(ticket =>
        ticket.isValidated &&
        ticket.validFrom &&
        ticket.validTo &&
        new Date(ticket.validFrom).getTime() <= now &&
        new Date(ticket.validTo).getTime() > now
      );

      const results = await Promise.all(
        validTickets.map(async ticket => {
          try {
            const response = await apiService.getTicketQr(ticket.id);

            return {
              id: ticket.id,
              token: response.token,
            };
          } catch (error) {
            console.error(
              `Błąd pobierania QR dla biletu ${ticket.id}:`,
              error
            );
            return null;
          }
        })
      );

      if (cancelled) return;

      const tokens: Record<number, string> = {};

      results.forEach(result => {
        if (result) {
          tokens[result.id] = result.token;
        }
      });

      setQrTokens(tokens);
    };

    void refreshQrTokens();

    const interval = setInterval(() => {
      void refreshQrTokens();
    }, 40000);

    return () => {
      cancelled = true;
      clearInterval(interval);
    };
  }, [isFocused, activeTicket]);

  const openTicketActivation = (ticketId: number) => {
    setSelectedTicketId(ticketId);
    setSelectedVehicleId(null);
    setShowVehiclePicker(true);
  };

  const handleActivateTicket = async (
    ticketId: number,
    vehicleId: number | null = null,
  ) => {
    if (isActivating) return;

    setIsActivating(true);

    try {
      await apiService.validateTicket(ticketId, vehicleId);

      setPurchasedTickets(items =>
        items.filter(ticket => ticket.id !== ticketId)
      );

      setTicketRefresh(value => value + 1);

      setShowVehiclePicker(false);
      setSelectedTicketId(null);
      setSelectedVehicleId(null);

      Alert.alert(
        'Sukces',
        'Bilet został aktywowany!',
      );

    } catch (error) {
      console.error('Błąd aktywacji biletu:', error);

      Alert.alert(
        'Błąd aktywacji',
        error instanceof Error
          ? error.message
          : 'Nie udało się aktywować biletu.',
      );

    } finally {
      setIsActivating(false);
    }
  };

  const handleActivationPress = (ticket: TicketDto) => {
    if (isActivating) return;

    if (ticket.scheduledTripId != null) {
      Alert.alert(
        'Aktywacja biletu',
        'Czy chcesz aktywować bilet na wybrane połączenie? ' +
        'Pojazd zostanie przypisany automatycznie.',
        [
          {
            text: 'Anuluj',
            style: 'cancel',
          },
          {
            text: 'Aktywuj',
            onPress: () => {
              void handleActivateTicket(ticket.id);
            },
          },
        ],
      );

      return;
    }

    setSelectedTicketId(ticket.id);
    setSelectedVehicleId(null);
    setShowVehiclePicker(true);
  };

  return (
    <SafeAreaView style={styles.container} edges={['top', 'left', 'right']}>
      <View style={styles.topBar}>
        <View style={styles.logoContainer}>
          <View style={styles.logoRow}>
            <Image source={Logo} style={styles.logo} resizeMode="contain" />
            <Text style={styles.brandName}>VeloCity</Text>
          </View>
          <Text style={styles.subtitle}>System Zarządzania Transportem</Text>
        </View>

        <TouchableOpacity 
          style={styles.walletHeaderCard}
          onPress={() => navigation.navigate('Main', {screen: 'PaymentHistory', params: { screen: 'Wallet' }})}
        >
          <Text style={styles.walletHeaderLabel}>Portfel 💳</Text>
          {isLoading ? (
            <ActivityIndicator size="small" color="#346699" style={{ marginTop: 2 }} />
          ) : (
            <Text style={styles.walletHeaderBalance}>{`${balance} PLN`}</Text>
          )}
        </TouchableOpacity>
      </View>

      <ScrollView contentContainerStyle={styles.scrollContent} showsVerticalScrollIndicator={false}>
        
        <View style={styles.welcomeSection}>
          <Text style={styles.greetingText}>Cześć, {user?.name}! 👋</Text>
          <Text style={styles.subtitleText}>Dokąd dzisiaj jedziemy?</Text>
        </View>

        <View style={styles.actionSection}>
          <View style={styles.authContent}>
            <Text style={styles.sectionTitle}>Twoje bilety</Text>
            {(historyFailed || activeFailed) && (
              <View>
                {activeFailed && (
                  <Text style={styles.ticketTime}>
                    Nie udało się odświeżyć aktywnych biletów.
                  </Text>
                )}

                {historyFailed && (
                  <Text style={styles.ticketTime}>
                    Nie udało się pobrać biletów do aktywacji.
                  </Text>
                )}

                <TouchableOpacity
                  style={styles.primaryButton}
                  onPress={() =>
                    setTicketRefresh(value => value + 1)
                  }
                >
                  <Text style={styles.buttonText}>
                    Odśwież bilety
                  </Text>
                </TouchableOpacity>
              </View>
            )}
            <Text style={styles.sectionTitle}>
              Bilety do aktywacji
            </Text>

            {historyState === 'loading' ? (
              <ActivityIndicator color="#346699" />
            ) : historyFailed ? null : purchasedTickets.length > 0 ? (
              purchasedTickets.map((ticket) => (
                <View
                  key={ticket.id}
                  style={styles.activeTicketCard}
                >
                  <Text style={styles.ticketLine}>
                    {ticket.ticketTypeName}
                  </Text>

                  <TicketConnectionDetails ticket={ticket} />

                  <Text style={styles.ticketTime}>
                    Status: Nieaktywowany
                  </Text>

                  <Text style={styles.ticketTime}>
                    Kupiono: {new Date(ticket.purchasedAt).toLocaleString('pl-PL')}
                  </Text>

                  <Text style={styles.ticketTime}>
                    Cena: {ticket.price.toFixed(2)} zł
                  </Text>

                  <TouchableOpacity
                    style={[
                      styles.primaryButton,
                      isActivating && {opacity: 0.5},
                    ]}
                    disabled={isActivating}
                    onPress={() => 
                      handleActivationPress(ticket)
                    }
                  >
                    <Text style={styles.buttonText}>
                      Aktywuj bilet
                    </Text>
                  </TouchableOpacity>
                </View>
              ))
            ) : (
              <Text style={styles.noTicketText}>
                Nie masz biletów oczekujących na aktywację.
              </Text>
            )}
            
            <Text style={styles.sectionTitle}>Twoje aktywne bilety</Text>
            {activeState === 'loading' && !activeTicket.length ? (
              <ActivityIndicator color="#346699" />
            ) : activeFailed && !activeTicket.length
              ? null
              : activeTicket.length > 0 ? (
                activeTicket.map((ticket) => (
                  <View
                    key={ticket.id}
                    style={[styles.activeTicketCard, styles.hasTicketCard]}
                  >
                    <Text style={styles.ticketLine}>
                      {ticket.ticketTypeName}
                    </Text>

                    <TicketConnectionDetails ticket={ticket} />

                    {ticket.vehicleId !== null && ticket.vehicleId !== undefined ? (
                      <Text style={styles.ticketType}>
                        Pojazd: #{ticket.vehicleId}
                      </Text>
                    ) : (
                      <Text style={styles.ticketType}>
                        Bilet sieciowy
                      </Text>
                    )}

                    <View>
                      <Text style={styles.ticketTime}>
                        Status: Bilet aktywowany
                      </Text>

                      <Text style={styles.ticketTime}>
                        Aktywowano:{' '}
                        {ticket.validFrom
                          ? new Date(ticket.validFrom).toLocaleString('pl-PL', {
                          timeZone: 'Europe/Warsaw',
                          day: '2-digit',
                          month: '2-digit',
                          year: 'numeric',
                          hour: '2-digit',
                          minute: '2-digit',
                          second: '2-digit',
                        })
                          : 'Brak danych'}
                      </Text>

                      <Text style={styles.ticketTime}>
                        {ticket.validTo
                          ? `Ważny do: ${new Date(ticket.validTo).toLocaleString('pl-PL', {
                          timeZone: 'Europe/Warsaw',
                          day: '2-digit',
                          month: '2-digit',
                          year: 'numeric',
                          hour: '2-digit',
                          minute: '2-digit',
                          second: '2-digit',
                        })}`
                          : 'Koniec ważności nieustalony'}
                      </Text>
                    </View>

                    <View style={styles.qrContainer}>
                      <Text style={styles.qrPlaceholder}>
                        📷 Bilet skasowany
                      </Text>

                      <Text style={styles.ticketIdText}>
                        ID: Velo-{ticket.id}
                      </Text>
                    </View>

                    {ticket.validTo &&
                      new Date(ticket.validTo).getTime() > Date.now() && (
                        <View
                          style={{
                            alignItems: 'center',
                            marginTop: 20,
                            marginBottom: 20,
                          }}>
                          <Text
                            style={{
                              fontSize: 16,
                              fontWeight: 'bold',
                              marginBottom: 12,
                              color: '#1A1C1E',
                            }}>
                            Kod QR biletu (demo)
                          </Text>

                          {qrTokens[ticket.id] ? (
                            <QRCode
                              value={qrTokens[ticket.id]}
                              size={180}
                              backgroundColor="white"
                              color="black"
                            />
                          ) : (
                            <Text style={styles.ticketTime}>
                              Kod QR niedostępny lub trwa jego odświeżanie.
                            </Text>
                          )}

                          <Text
                            style={{
                              marginTop: 10,
                              fontSize: 12,
                              color: '#666',
                            }}>
                            Demonstracyjny kod — wymaga weryfikacji w systemie
                          </Text>
                        </View>
                      )}
                  </View>
                ))
            ) : (
              <View style={styles.activeTicketCard}>
                <Text style={styles.noTicketText}>
                  Brak aktywnych biletów w tej chwili.
                </Text>
              </View>
            )}

            <TouchableOpacity 
              style={styles.primaryButton}
              onPress={() => navigation.navigate('PurchaseTicket')}
            >
              <Text style={styles.buttonText}>🎫 Kup nowy bilet</Text>
            </TouchableOpacity>
            <TouchableOpacity
              style={styles.historyButton}
              onPress={() => navigation.navigate('TicketHistory')}
            >
              <Text style={styles.historyButtonText}>
                Historia biletów
              </Text>
            </TouchableOpacity>
          </View>
        </View>

      </ScrollView>
      <Modal
        visible={showVehiclePicker}
        transparent
        animationType="slide"
        onRequestClose={() => {
          if (!isActivating) {
            setShowVehiclePicker(false);
          }
        }}
      >
  <View style={styles.modalOverlay}>
    <View style={styles.modalContent}>
      <Text style={styles.sectionTitle}>
        Wybierz pojazd
      </Text>

      <Text style={styles.ticketTime}>
        Wybierz pojazd, w którym chcesz aktywować bilet.
      </Text>

      <ScrollView style={{ maxHeight: 300 }}>
        {loadingVehicles ? (
          <ActivityIndicator color="#346699" />
        ) : vehiclesFailed ? (
          <Text>
            Nie udało się pobrać pojazdów.
            Zamknij okno i spróbuj ponownie.
          </Text>
        ) : vehicles.length > 0 ? (
          vehicles.map((vehicle) => (
            <TouchableOpacity
              key={vehicle.id}
              style={[
                styles.vehicleOption,
                selectedVehicleId === vehicle.id &&
                  styles.selectedVehicle,
              ]}
              disabled={isActivating}
              onPress={() => setSelectedVehicleId(vehicle.id)}
            >
              <Text>
                Pojazd #{vehicle.id}
              </Text>
            </TouchableOpacity>
          ))
        ) : (
          <Text>Brak dostępnych pojazdów.</Text>
        )}
      </ScrollView>

      <TouchableOpacity
        style={[
          styles.primaryButton,
          (selectedVehicleId === null || isActivating) && { opacity: 0.5 },
        ]}
        disabled={
          selectedTicketId === null ||
          selectedVehicleId === null ||
          isActivating ||
          loadingVehicles ||
          vehiclesFailed
        }
        onPress={() => {
          if (
            selectedTicketId === null ||
            selectedVehicleId === null
          ) {
            return;
          }

          void handleActivateTicket(
            selectedTicketId,
            selectedVehicleId,
          );
        }}
      >
        {isActivating ? (
          <ActivityIndicator color="#FFF" />
        ) : (
          <Text style={styles.buttonText}>
            Potwierdź wybór
          </Text>
        )}
      </TouchableOpacity>

      <TouchableOpacity
        disabled={isActivating}
        onPress={() => setShowVehiclePicker(false)}
        style={{ marginTop: 16 }}
      >
        <Text style={{ textAlign: 'center' }}>
          Anuluj
        </Text>
      </TouchableOpacity>
    </View>
  </View>
</Modal>
    </SafeAreaView>
  );
};



export default PassengerDashboard;

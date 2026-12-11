import React, {useEffect, useState} from 'react';

import {
  ActivityIndicator,
  FlatList,
  Pressable,
  StyleSheet,
  Text,
  View,
} from 'react-native';

import {
  SafeAreaView,
} from 'react-native-safe-area-context';

import type {
  NativeStackScreenProps,
} from '@react-navigation/native-stack';

import type {
  RootStackParamList,
} from '../navigation/types';

import type {
  PassengerTripDetailsDto,
} from '../types/connections';

import apiService from '../api/apiService';
import TripRouteMap from '../components/TripRouteMap';

import {useAuthStore} from '../store/useAuthStore';

type Props = NativeStackScreenProps<
  RootStackParamList,
  'ConnectionDetails'
>;

function formatTime(value: string): string {
  return value.slice(11, 16);
}

function formatDate(value: string): string {
  return value
    .slice(0, 10)
    .split('-')
    .reverse()
    .join('.');
}

export default function ConnectionDetailsScreen({
  route,
  navigation,
}: Props) {

  const {
    scheduledTripId,
    serviceDate,
    connection,
    selectedRouteStopId,
  } = route.params;

  const [details, setDetails] =
    useState<PassengerTripDetailsDto | null>(null);

  const [loading, setLoading] = useState(true);

  const [error, setError] =
    useState<string | null>(null);

  const [showMap, setShowMap] = useState(false);

  const [retryCount, setRetryCount] = useState(0);

  const isPassenger = useAuthStore(
    state => state.user?.role === 'Passenger',
  );

  useEffect(() => {
    let active = true;

    const loadDetails = async () => {
      setLoading(true);
      setError(null);
      setDetails(null);

      try {
        const result =
          await apiService.getPassengerTripDetails(
            scheduledTripId,
            serviceDate,
          );

        if (active) {
          setDetails(result);
        }

      } catch (err) {
        if (active) {
          setError(
            err instanceof Error
              ? err.message
              : 'Nie udało się pobrać szczegółów.',
          );
        }
      } finally {
        if (active) {
          setLoading(false);
        }
      }
    };

    void loadDetails();

    return () => {
      active = false;
    };

  }, [
    scheduledTripId,
    serviceDate,
    retryCount,
  ]);

    const stops = details?.stops ?? [];

  const fromIndex = connection
    ? stops.findIndex(stop =>
        stop.stopId === connection.fromStopId &&
        stop.departureAt === connection.departureAt,
      )
    : stops.findIndex(stop =>
        stop.routeStopId === selectedRouteStopId,
      );

  const toIndex = connection
    ? stops.findIndex((stop, index) =>
        index > fromIndex &&
        stop.stopId === connection.toStopId &&
        stop.arrivalAt === connection.arrivalAt,
      )
    : -1;

  const journeyMatches =
    fromIndex >= 0 &&
    toIndex > fromIndex;

  const canPurchase = Boolean(
    connection &&
    details?.isComplete &&
    journeyMatches &&
    stops[fromIndex]?.canBoard &&
    stops[toIndex]?.isActive
  );

  const mapStops = journeyMatches
    ? stops.slice(fromIndex, toIndex + 1)
    : stops;

  return (
    <SafeAreaView
      style={styles.container}
      edges={['bottom', 'left', 'right']}>

      {loading ? (

        <ActivityIndicator
          size="large"
          color="#346699"
          style={styles.loader}
        />

      ) : error ? (

        <View style={styles.errorContainer}>

          <Text style={styles.error}>
            {error}
          </Text>

          <Pressable
            style={styles.secondaryButton}
            onPress={() =>
              setRetryCount(value => value + 1)
            }>

            <Text style={styles.link}>
              Spróbuj ponownie
            </Text>

          </Pressable>

        </View>

      ) : details ? (

        <>

          <FlatList
            data={stops}
            contentContainerStyle={styles.content}
            keyExtractor={item =>
              String(item.routeStopId)
            }

            ListHeaderComponent={

              <View style={styles.summary}>

                <Text style={styles.line}>
                  Linia {details.lineNumber}
                </Text>

                <Text style={styles.routeName}>
                  {details.routeName}
                </Text>

                <Text style={styles.date}>
                  Data kursowania: {
                    formatDate(serviceDate)
                  }
                </Text>

                {connection && (
                  <>
                    <Text style={styles.hours}>
                      {connection.departureTime}
                      {' → '}
                      {connection.arrivalTime}
                    </Text>

                    <Text style={styles.journey}>
                      {connection.fromStopName}
                      {' → '}
                      {connection.toStopName}
                    </Text>

                    <Text style={styles.date}>
                      Czas podróży: {
                        Math.round(
                          connection.durationMinutes,
                        )
                      } min
                    </Text>
                  </>
                )}

                {!details.isComplete && (
                  <Text style={styles.warning}>
                    Rozkład kursu jest niekompletny.
                  </Text>
                )}

                <Pressable
                  style={styles.secondaryButton}
                  onPress={() =>
                    setShowMap(value => !value)
                  }>

                  <Text style={styles.link}>
                    {showMap
                      ? 'Ukryj mapę'
                      : 'Pokaż przystanki na mapie'}
                  </Text>

                </Pressable>

                {showMap && (
                <TripRouteMap
                    stops={mapStops}
                    geometry={details.geometry}
                />
                )}

                <Text style={styles.sectionTitle}>
                  Przystanki na trasie
                </Text>

              </View>
            }

            renderItem={({item, index}) => {

              const isStart = index === fromIndex;

              const isEnd = index === toIndex;

              const isInJourney =
                journeyMatches &&
                index >= fromIndex &&
                index <= toIndex;

              return (

                <View style={styles.stopRow}>

                  <View style={styles.timeline}>

                    {index > 0 && (
                      <View style={[
                        styles.topLine,
                        isInJourney &&
                          !isStart &&
                          styles.selectedLine,
                      ]}/>
                    )}

                    <View style={[
                      styles.dot,
                      (isStart || isEnd) &&
                        styles.selectedDot,
                    ]}/>

                    {index < stops.length - 1 && (
                      <View style={[
                        styles.bottomLine,
                        isInJourney &&
                          !isEnd &&
                          styles.selectedLine,
                      ]}/>
                    )}

                  </View>

                  <View style={styles.stopContent}>

                    <Text style={[
                      styles.stopName,
                      (isStart || isEnd) &&
                        styles.selectedStopName,
                    ]}>
                      {item.stopName}
                    </Text>

                    {isStart && (
                      <Text style={styles.stopLabel}>
                        {connection
                          ? 'Wsiadasz'
                          : 'Wybrany przystanek'}
                      </Text>
                    )}

                    {isEnd && (
                      <Text style={styles.stopLabel}>
                        Wysiadasz
                      </Text>
                    )}

                    {!item.isActive && (
                      <Text style={styles.warning}>
                        Przystanek nieaktywny
                      </Text>
                    )}

                    {item.arrivalAt.slice(0, 10) !==
                      serviceDate && (
                        <Text style={styles.date}>
                          {formatDate(item.arrivalAt)}
                        </Text>
                    )}

                  </View>

                  <View style={styles.timeColumn}>

                    <Text style={styles.stopTime}>
                      {formatTime(
                        isStart
                          ? item.departureAt
                          : item.arrivalAt,
                      )}
                    </Text>

                    {!isStart &&
                      !isEnd &&
                      item.arrivalAt !==
                        item.departureAt && (

                        <Text style={styles.date}>
                          Odj. {
                            formatTime(item.departureAt)
                          }
                        </Text>

                    )}

                  </View>

                </View>
              );
            }}
          />

          {isPassenger && connection && (

            <View style={styles.footer}>

              {!canPurchase && (
                <Text style={styles.warning}>
                  Zakup biletu jest niedostępny.
                  Sprawdź aktualny rozkład.
                </Text>
              )}

              <Pressable
                disabled={!canPurchase}
                style={[
                  styles.purchaseButton,
                  !canPurchase &&
                    styles.disabledButton,
                ]}
                onPress={() =>
                  navigation.navigate(
                    'PurchaseTicket',
                    {connection},
                  )
                }>

                <Text style={styles.purchaseText}>
                  Kup bilet
                </Text>

              </Pressable>

            </View>

          )}

        </>

      ) : null}

    </SafeAreaView>
  );
}

const styles = StyleSheet.create({
  container: {
    flex: 1,
    backgroundColor: '#F5F7FA',
  },
  content: {
    padding: 16,
    paddingBottom: 24,
  },
  summary: {
    marginBottom: 12,
  },
  line: {
    fontSize: 26,
    fontWeight: '700',
    color: '#346699',
  },
  routeName: {
    fontSize: 16,
    color: '#334155',
    marginTop: 4,
  },
  date: {
    fontSize: 12,
    color: '#64748B',
    marginTop: 4,
  },
  hours: {
    fontSize: 28,
    fontWeight: '700',
    color: '#172033',
    marginTop: 16,
  },
  journey: {
    fontSize: 15,
    color: '#334155',
    marginVertical: 8,
  },
  sectionTitle: {
    fontSize: 18,
    fontWeight: '700',
    color: '#172033',
    marginTop: 20,
  },
  stopRow: {
    flexDirection: 'row',
    alignItems: 'center',
    backgroundColor: '#FFFFFF',
    minHeight: 64,
    paddingRight: 16,
  },
  timeline: {
    width: 36,
    alignSelf: 'stretch',
    alignItems: 'center',
    justifyContent: 'center',
  },
  dot: {
    width: 12,
    height: 12,
    borderRadius: 6,
    backgroundColor: '#FFFFFF',
    borderWidth: 2,
    borderColor: '#94A3B8',
    zIndex: 1,
  },
  selectedDot: {
    borderColor: '#346699',
    backgroundColor: '#346699',
  },
  topLine: {
    position: 'absolute',
    top: 0,
    bottom: '50%',
    width: 2,
    backgroundColor: '#CBD5E1',
  },
  bottomLine: {
    position: 'absolute',
    top: '50%',
    bottom: 0,
    width: 2,
    backgroundColor: '#CBD5E1',
  },
  selectedLine: {
    backgroundColor: '#346699',
  },
  stopContent: {
    flex: 1,
    paddingVertical: 12,
    paddingRight: 8,
  },
  stopName: {
    fontSize: 14,
    color: '#334155',
  },
  selectedStopName: {
    color: '#346699',
    fontWeight: '700',
  },
  stopLabel: {
    fontSize: 12,
    color: '#346699',
    marginTop: 4,
  },
  timeColumn: {
    alignItems: 'flex-end',
  },
  stopTime: {
    fontSize: 15,
    fontWeight: '600',
    color: '#172033',
  },
  secondaryButton: {
    borderWidth: 1,
    borderColor: '#346699',
    backgroundColor: '#FFFFFF',
    borderRadius: 12,
    padding: 14,
    marginTop: 16,
    alignItems: 'center',
  },
  link: {
    color: '#346699',
    fontWeight: '600',
  },
  footer: {
    backgroundColor: '#FFFFFF',
    padding: 16,
    borderTopWidth: 1,
    borderTopColor: '#E2E8F0',
  },
  purchaseButton: {
    backgroundColor: '#346699',
    padding: 16,
    alignItems: 'center',
    borderRadius: 12,
  },
  purchaseText: {
    fontSize: 16,
    color: '#FFFFFF',
    fontWeight: '700',
  },
  disabledButton: {
    opacity: 0.5,
  },
  warning: {
    fontSize: 12,
    color: '#B45309',
    marginVertical: 8,
  },
  loader: {
    marginTop: 40,
  },
  errorContainer: {
    padding: 20,
  },
  error: {
    color: '#DC2626',
  },
});
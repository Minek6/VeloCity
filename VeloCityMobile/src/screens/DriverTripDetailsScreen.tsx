import React, {
  useCallback,
  useState,
} from 'react';

import {
  ActivityIndicator,
  RefreshControl,
  ScrollView,
  StyleSheet,
  Text,
  TouchableOpacity,
  View,
} from 'react-native';

import {useFocusEffect} from '@react-navigation/native';

import {SafeAreaView} from 'react-native-safe-area-context';

import type {
  NativeStackScreenProps,
} from '@react-navigation/native-stack';

import type {
  RootStackParamList,
} from '../navigation/types';

import type {
  DriverTripDetailsDto,
  TripStatus,
} from '../types/trip';

import apiService from '../api/apiService';

import TripRouteMap from '../components/TripRouteMap';

type Props = NativeStackScreenProps<
  RootStackParamList,
  'DriverTripDetails'
>;

const STATUS_LABELS: Record<TripStatus, string> = {
  Scheduled: 'Zaplanowany',
  InProgress: 'W trakcie',
  Completed: 'Zakończony',
  Cancelled: 'Anulowany',
};

const STATUS_COLORS: Record<TripStatus, string> = {
  Scheduled: '#D97706',
  InProgress: '#16A34A',
  Completed: '#64748B',
  Cancelled: '#DC2626',
};

function formatTime(
  value: string,
  serviceDate: string,
): string {
  const time = value.slice(11, 16);

  const date = value.slice(0, 10);

  return date !== serviceDate
    ? `${time} (${formatDate(date)})`
    : time;
}

function formatDate(value: string): string {
  return value
    .slice(0, 10)
    .split('-')
    .reverse()
    .join('.');
}

export default function DriverTripDetailsScreen({
  route,
}: Props) {
  const {tripId} = route.params;

  const [details, setDetails] =
    useState<DriverTripDetailsDto | null>(null);

  const [loading, setLoading] = useState(true);

  const [error, setError] =
    useState<string | null>(null);

  const [showMap, setShowMap] = useState(false);

  const [reloadVersion, setReloadVersion] =
    useState(0);

  useFocusEffect(
    useCallback(() => {
      let active = true;

      setLoading(true);
      setError(null);
      setDetails(null);

      const loadDetails = async () => {
        try {
          const result =
            await apiService.getMyTripDetails(tripId);

          if (active) {
            setDetails(result);
          }
        } catch (err) {
          if (active) {
            setDetails(null);

            setError(
              err instanceof Error
                ? err.message
                : 'Nie udało się pobrać realizacji.',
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
    }, [tripId, reloadVersion]),
  );

  const reload = () => {
    setReloadVersion(value => value + 1);
  };

  const trip = details?.trip;

  const stops = details?.stops ?? [];

  return (
    <SafeAreaView
      style={styles.container}
      edges={['bottom', 'left', 'right']}>

      <ScrollView
        contentContainerStyle={styles.content}
        refreshControl={
          <RefreshControl
            refreshing={loading}
            onRefresh={reload}
            colors={['#346699']}
          />
        }>

        {loading && (
          <ActivityIndicator
            color="#346699"
            size="large"
            style={styles.loader}
          />
        )}

        {error && (
          <View style={styles.errorCard}>

            <Text style={styles.errorText}>
              {error}
            </Text>

            <TouchableOpacity onPress={reload}>
              <Text style={styles.link}>
                Spróbuj ponownie
              </Text>
            </TouchableOpacity>

          </View>
        )}

        {!loading && trip && details && (
          <>
            <View style={styles.card}>

              <View style={styles.cardHeader}>

                <Text style={styles.line}>
                  Linia {trip.lineName}
                </Text>

                <Text
                  style={[
                    styles.status,
                    {
                      color:
                        STATUS_COLORS[trip.status],
                    },
                  ]}>

                  {STATUS_LABELS[trip.status]}

                </Text>

              </View>

              <Text style={styles.route}>
                {trip.routeName ?? 'Brak nazwy trasy'}
              </Text>

              <View style={styles.divider} />

              <Text style={styles.detail}>
                Realizacja: #{trip.id}
              </Text>

              <Text style={styles.detail}>
                Data: {formatDate(trip.date)}
              </Text>

              <Text style={styles.detail}>
                Pojazd: {trip.vehicleSideNumber}
              </Text>

              <Text style={styles.detail}>
                Kierowca: {trip.driverName}
              </Text>

              <Text style={styles.detail}>
                Liczba przystanków: {stops.length}
              </Text>

              {details.geometry && (
                <Text style={styles.detail}>
                  Długość trasy:{' '}
                  {(details.geometry.distanceMeters / 1000)
                    .toFixed(2)} km
                </Text>
              )}

              {stops.length > 0 && (
                <TouchableOpacity
                  style={styles.mapButton}
                  onPress={() =>
                    setShowMap(value => !value)
                  }>

                  <Text style={styles.link}>
                    {showMap
                      ? 'Ukryj mapę'
                      : 'Pokaż mapę trasy'}
                  </Text>

                </TouchableOpacity>
              )}

              {showMap && stops.length > 0 && (
                <TripRouteMap
                  stops={stops}
                  geometry={details.geometry}
                />
              )}

            </View>

            <View style={styles.card}>

              <Text style={styles.sectionTitle}>
                Plan przejazdu
              </Text>

              {stops.length === 0 && (
                <Text style={styles.detail}>
                  Brak zapisanych przystanków.
                </Text>
              )}

              {stops.map((stop, index) => {
                const isFirst = index === 0;

                const isLast =
                  index === stops.length - 1;

                return (
                  <View
                    key={stop.routeStopId}
                    style={styles.stopRow}>

                    <View style={styles.timeline}>

                      <View
                        style={[
                          styles.stopDot,
                          {
                            backgroundColor:
                              isFirst
                                ? '#16A34A'
                                : isLast
                                  ? '#DC2626'
                                  : '#346699',
                          },
                        ]}>

                        <Text style={styles.stopNumber}>
                          {index + 1}
                        </Text>

                      </View>

                      {!isLast && (
                        <View style={styles.timelineLine} />
                      )}

                    </View>

                    <View style={styles.stopContent}>

                      <Text style={styles.stopName}>
                        {stop.stopName}
                      </Text>

                      {!stop.isActive && (
                        <Text style={styles.inactiveStop}>
                          Przystanek nieaktywny
                        </Text>
                      )}

                      <Text style={styles.detail}>
                        Przyjazd:{' '}
                        {formatTime(
                          stop.arrivalAt,
                          trip.date,
                        )}
                      </Text>

                      <Text style={styles.detail}>
                        Odjazd:{' '}
                        {formatTime(
                          stop.departureAt,
                          trip.date,
                        )}
                      </Text>

                    </View>

                  </View>
                );
              })}

            </View>
          </>
        )}

      </ScrollView>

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
    paddingBottom: 32,
  },

  card: {
    backgroundColor: '#FFFFFF',
    borderRadius: 16,
    padding: 18,
    marginBottom: 16,
    borderWidth: 1,
    borderColor: '#E1E8EB',
    elevation: 2,
  },

  cardHeader: {
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'space-between',
    gap: 8,
  },

  line: {
    color: '#346699',
    fontSize: 28,
    fontWeight: '800',
  },

  status: {
    fontSize: 14,
    fontWeight: '600',
  },

  route: {
    fontSize: 17,
    fontWeight: '600',
    color: '#1A1C1E',
    marginTop: 8,
  },

  divider: {
    height: 1,
    backgroundColor: '#E2E8F0',
    marginVertical: 14,
  },

  detail: {
    color: '#64748B',
    fontSize: 14,
    marginBottom: 6,
  },

  sectionTitle: {
    fontSize: 20,
    color: '#1A1C1E',
    fontWeight: '700',
    marginBottom: 20,
  },

  mapButton: {
    borderWidth: 1,
    borderColor: '#346699',
    borderRadius: 10,
    alignItems: 'center',
    padding: 12,
    marginTop: 12,
  },

  link: {
    color: '#346699',
    fontWeight: '600',
    fontSize: 14,
  },

  stopRow: {
    flexDirection: 'row',
    minHeight: 90,
  },

  timeline: {
    width: 36,
    alignItems: 'center',
  },

  stopDot: {
    width: 28,
    height: 28,
    borderRadius: 14,
    alignItems: 'center',
    justifyContent: 'center',
  },

  stopNumber: {
    color: '#FFFFFF',
    fontSize: 12,
    fontWeight: '700',
  },

  timelineLine: {
    width: 3,
    flex: 1,
    backgroundColor: '#CBD5E1',
  },

  stopContent: {
    flex: 1,
    paddingLeft: 12,
    paddingBottom: 18,
  },

  stopName: {
    color: '#1A1C1E',
    fontSize: 16,
    fontWeight: '600',
    marginBottom: 8,
  },

  inactiveStop: {
    color: '#DC2626',
    fontSize: 12,
    marginBottom: 6,
  },

  errorCard: {
    backgroundColor: '#FEE2E2',
    borderRadius: 12,
    padding: 16,
  },

  errorText: {
    color: '#B91C1C',
    marginBottom: 12,
  },

  loader: {
    marginVertical: 24,
  },
});
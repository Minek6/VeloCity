import React, {
  useCallback,
  useRef,
  useState,
} from 'react';

import {
  ActivityIndicator,
  Alert,
  StyleSheet,
  Text,
  TouchableOpacity,
  View,
} from 'react-native';

import {
  useFocusEffect,
  useNavigation,
} from '@react-navigation/native';

import type {
  NativeStackNavigationProp,
} from '@react-navigation/native-stack';

import type {
  RootStackParamList,
} from '../navigation/types';

import type {
  TripDto,
  TripStatus,
} from '../types/trip';

import apiService from '../api/apiService';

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

function formatTime(value: string | null): string {
  if (!value) {
    return '—';
  }

  const match = value.match(
    /^(?:(\d+)\.)?(\d{1,2}):(\d{2})/,
  );

  if (!match) {
    return value;
  }

  const days = Number(match[1] ?? 0);

  const time =
    `${match[2].padStart(2, '0')}:${match[3]}`;

  return days > 0
    ? `${time} (+${days} d)`
    : time;
}

function formatDate(value: string): string {
  return value.split('-').reverse().join('.');
}

export default function DriverTripsPanel() {

  const navigation = useNavigation<
    NativeStackNavigationProp<RootStackParamList>
  >();

  const [trips, setTrips] = useState<TripDto[]>([]);

  const [isLoading, setIsLoading] = useState(true);

  const [busyId, setBusyId] =
    useState<number | null>(null);

  const [error, setError] =
    useState<string | null>(null);

  const focusedRef = useRef(false);

  const requestIdRef = useRef(0);

  const actionRef = useRef<number | null>(null);

  const loadTrips = useCallback(async () => {

    if (!focusedRef.current) {
      return;
    }

    const requestId = ++requestIdRef.current;

    setIsLoading(true);
    setError(null);

    try {

      const result = await apiService.getMyTrips();

      if (
        focusedRef.current &&
        requestId === requestIdRef.current
      ) {
        setTrips(result);
      }

    } catch (err) {

      if (
        focusedRef.current &&
        requestId === requestIdRef.current
      ) {

        setTrips([]);

        setError(
          err instanceof Error
            ? err.message
            : 'Nie udało się pobrać realizacji.',
        );
      }

    } finally {

      if (
        focusedRef.current &&
        requestId === requestIdRef.current
      ) {
        setIsLoading(false);
      }
    }

  }, []);

  useFocusEffect(
    useCallback(() => {

      focusedRef.current = true;

      setBusyId(actionRef.current);

      void loadTrips();

      return () => {
        focusedRef.current = false;
        requestIdRef.current++;
      };

    }, [loadTrips]),
  );

  const runAction = async (
    trip: TripDto,
    action: 'start' | 'complete',
  ) => {

    if (
      !focusedRef.current ||
      actionRef.current !== null
    ) {
      return;
    }

    actionRef.current = trip.id;

    setBusyId(trip.id);

    try {

      if (action === 'start') {
        await apiService.startTrip(trip.id);
      } else {
        await apiService.completeTrip(trip.id);
      }

    } catch (err) {

      if (focusedRef.current) {
        Alert.alert(
          'Błąd operacji',
          err instanceof Error
            ? err.message
            : 'Nie udało się zmienić statusu kursu.',
        );
      }

    } finally {

      if (focusedRef.current) {
        await loadTrips();
      }

      actionRef.current = null;

      if (focusedRef.current) {
        setBusyId(null);
      }
    }
  };

  const confirmAction = (
    trip: TripDto,
    action: 'start' | 'complete',
  ) => {

    const isStart = action === 'start';

    Alert.alert(
      isStart
        ? 'Rozpoczęcie kursu'
        : 'Zakończenie kursu',

      isStart
        ? `Czy rozpocząć kurs linii ${trip.lineName}?`
        : `Czy zakończyć kurs linii ${trip.lineName}?`,

      [
        {
          text: 'Wróć',
          style: 'cancel',
        },
        {
          text: 'Potwierdź',
          onPress: () => {
            void runAction(trip, action);
          },
        },
      ],
    );
  };

  const activeTrip = trips.find(
    trip => trip.status === 'InProgress',
  );

  const actionsDisabled =
    isLoading || busyId !== null;

  return (
    <View>

      <View style={styles.statusBanner}>

        <View
          style={[
            styles.statusDot,
            {
              backgroundColor: isLoading || error
                ? '#64748B'
                : activeTrip
                  ? '#16A34A'
                  : '#D97706',
            },
          ]}
        />

        <Text style={styles.statusText}>

          {isLoading
            ? 'Pobieranie statusu...'
            : error
              ? 'Status niedostępny'
              : activeTrip
                ? `W trasie – linia ${activeTrip.lineName}`
                : 'Postój / oczekiwanie'}

        </Text>

      </View>

      <View style={styles.header}>

        <Text style={styles.title}>
          Moje realizacje
        </Text>

        <TouchableOpacity
          disabled={actionsDisabled}
          onPress={() => loadTrips()}>

          <Text style={styles.refresh}>
            Odśwież
          </Text>

        </TouchableOpacity>

      </View>

      <Text style={styles.subtitle}>
        Dzisiejsze i jutrzejsze kursy
      </Text>

      {isLoading && (
        <ActivityIndicator
          color="#346699"
          style={styles.loader}
        />
      )}

      {error && (
        <Text style={styles.error}>
          {error}
        </Text>
      )}

      {!isLoading && !error && trips.length === 0 && (
        <Text style={styles.empty}>
          Nie masz przypisanych realizacji.
        </Text>
      )}

      {trips.map(trip => (

        <View
          key={trip.id}
          style={styles.card}>

          <View style={styles.cardHeader}>

            <Text style={styles.line}>
              Linia {trip.lineName}
            </Text>

            <Text
              style={[
                styles.status,
                {
                  color: STATUS_COLORS[trip.status],
                },
              ]}>

              {STATUS_LABELS[trip.status]}

            </Text>

          </View>

          <Text style={styles.route}>
            {trip.routeName ?? 'Brak nazwy wariantu'}
          </Text>

          <View style={styles.divider} />

          <Text style={styles.detail}>
            Data: {formatDate(trip.date)}
          </Text>

          <Text style={styles.detail}>
            Realizacja: #{trip.id}
          </Text>

          <Text style={styles.detail}>
            Pojazd: {trip.vehicleSideNumber}
          </Text>

          <Text style={styles.hours}>
            {formatTime(trip.plannedDepartureTime)}
            {' – '}
            {formatTime(trip.plannedArrivalTime)}
          </Text>

          <TouchableOpacity
            style={styles.detailsButton}
            disabled={actionsDisabled}
            onPress={() =>
              navigation.navigate(
                'DriverTripDetails',
                {tripId: trip.id},
              )
            }>

            <Text style={styles.detailsButtonText}>
              Szczegóły kursu
            </Text>

          </TouchableOpacity>

          {trip.status === 'Scheduled' &&
            !activeTrip && (

              <TouchableOpacity
                disabled={actionsDisabled}
                style={[
                  styles.actionButton,
                  styles.startButton,
                  actionsDisabled &&
                    styles.disabledButton,
                ]}
                onPress={() =>
                  confirmAction(trip, 'start')
                }>

                <Text style={styles.buttonText}>
                  {busyId === trip.id
                    ? 'Zapisywanie...'
                    : 'Rozpocznij kurs'}
                </Text>

              </TouchableOpacity>
          )}

          {trip.status === 'InProgress' && (

            <TouchableOpacity
              disabled={actionsDisabled}
              style={[
                styles.actionButton,
                styles.completeButton,
                actionsDisabled &&
                  styles.disabledButton,
              ]}
              onPress={() =>
                confirmAction(trip, 'complete')
              }>

              <Text style={styles.buttonText}>
                {busyId === trip.id
                  ? 'Zapisywanie...'
                  : 'Zakończ kurs'}
              </Text>

            </TouchableOpacity>

          )}

        </View>

      ))}

    </View>
  );
}

const styles = StyleSheet.create({

  statusBanner: {
    backgroundColor: '#FFFFFF',
    borderRadius: 10,
    padding: 14,
    flexDirection: 'row',
    alignItems: 'center',
    marginBottom: 20,
  },

  statusDot: {
    width: 10,
    height: 10,
    borderRadius: 5,
    marginRight: 10,
  },

  statusText: {
    color: '#1A1C1E',
    fontWeight: '600',
    fontSize: 14,
  },

  header: {
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'space-between',
  },

  title: {
    fontSize: 21,
    fontWeight: '700',
    color: '#1A1C1E',
  },

  subtitle: {
    color: '#64748B',
    fontSize: 13,
    marginTop: 6,
    marginBottom: 16,
  },

  refresh: {
    color: '#346699',
    fontWeight: '600',
    paddingVertical: 8,
  },

  card: {
    backgroundColor: '#FFFFFF',
    borderRadius: 16,
    padding: 18,
    marginBottom: 16,
    borderWidth: 1,
    borderColor: '#E1E8EF',
    elevation: 2,
  },

  cardHeader: {
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'space-between',
    gap: 8,
  },

  line: {
    fontSize: 26,
    color: '#346699',
    fontWeight: '800',
  },

  status: {
    fontSize: 13,
    fontWeight: '600',
  },

  route: {
    color: '#1A1C1E',
    fontSize: 16,
    fontWeight: '600',
    marginTop: 10,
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

  hours: {
    color: '#1A1C1E',
    fontSize: 20,
    fontWeight: '700',
    marginTop: 6,
    marginBottom: 6,
  },

  detailsButton: {
    borderWidth: 1,
    borderColor: '#346699',
    borderRadius: 12,
    padding: 14,
    alignItems: 'center',
    marginTop: 12,
  },

  detailsButtonText: {
    color: '#346699',
    fontSize: 15,
    fontWeight: '600',
  },

  actionButton: {
    padding: 16,
    borderRadius: 12,
    alignItems: 'center',
    marginTop: 14,
  },

  startButton: {
    backgroundColor: '#16A34A',
  },

  completeButton: {
    backgroundColor: '#E74C3C',
  },

  disabledButton: {
    opacity: 0.5,
  },

  buttonText: {
    color: '#FFFFFF',
    fontSize: 16,
    fontWeight: '700',
  },

  error: {
    color: '#B91C1C',
    backgroundColor: '#FEE2E2',
    padding: 14,
    borderRadius: 10,
    marginBottom: 16,
  },

  empty: {
    textAlign: 'center',
    color: '#64748B',
    paddingVertical: 20,
  },

  loader: {
    marginVertical: 20,
  },

});
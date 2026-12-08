import React, {useEffect, useState} from 'react';

import {
  ActivityIndicator,
  Pressable,
  ScrollView,
  StyleSheet,
  Text,
  View,
} from 'react-native';

import {useIsFocused} from '@react-navigation/native';

import apiService from '../api/apiService';

import type {
  MapStopDto,
  StopArrivalDto,
} from '../types/map';

import {useNavigation} from '@react-navigation/native';

import type {
  NativeStackNavigationProp,
} from '@react-navigation/native-stack';

import type {
  RootStackParamList,
} from '../navigation/types';

type Props = {
  stop: MapStopDto;
  onClose: () => void;
};

export default function StopArrivalsPanel({
  stop,
  onClose,
}: Props) {

  const navigation = useNavigation<
    NativeStackNavigationProp<RootStackParamList>
  >();

  const [arrivals, setArrivals] =
    useState<StopArrivalDto[]>([]);

  const [loading, setLoading] = useState(true);

  const [error, setError] =
    useState<string | null>(null);

  const [refreshCount, setRefreshCount] =
    useState(0);

  const isFocused = useIsFocused();

  useEffect(() => {

    if (!isFocused) {
      return;
    }

    let active = true;
    let busy = false;

    const loadArrivals = async () => {

      if (busy) {
        return;
      }

      busy = true;
      setLoading(true);

      try {
        const response =
          await apiService.getStopArrivals(stop.id);

        if (active) {
          setArrivals(response);
          setError(null);
        }
      } catch (err) {
        if (active) {
          setArrivals([]);
          setError(
            err instanceof Error
              ? err.message
              : 'Nie udało się pobrać przyjazdów.',
          );
        }
      } finally {
        busy = false;

        if (active) {
          setLoading(false);
        }
      }
    };

    void loadArrivals();

    const interval = setInterval(() => {
      void loadArrivals();
    }, 30000);

    return () => {
      active = false;
      clearInterval(interval);
    };

  }, [stop.id, isFocused, refreshCount]);

  return (
    <View style={styles.container}>

      <View style={styles.header}>

        <View style={styles.headerText}>

          <Text style={styles.stopName}>
            {stop.name}
          </Text>

          <Text style={styles.subtitle}>
            Najbliższe przyjazdy
          </Text>

        </View>

        <Pressable onPress={onClose}>
          <Text style={styles.close}>✕</Text>
        </Pressable>

      </View>

      {loading && arrivals.length === 0 && (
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

      {!loading && !error &&
        arrivals.length === 0 && (
          <Text style={styles.empty}>
            Brak przyjazdów w ciągu
            najbliższych 24 godzin.
          </Text>
        )}

      <ScrollView
        style={styles.arrivalsList}
        nestedScrollEnabled={true}>

        {arrivals.map(arrival => (

          <Pressable
            key={
              `${arrival.scheduledTripId}-` +
              `${arrival.routeStopId}-` +
              `${arrival.serviceDate}`
            }
            style={styles.arrivalRow}

            onPress={() =>
              navigation.navigate('ConnectionDetails', {
                scheduledTripId: arrival.scheduledTripId,
                serviceDate: arrival.serviceDate,
                selectedRouteStopId: arrival.routeStopId,
              })
            }>

            <View style={styles.lineBox}>

              <Text style={styles.lineNumber}>
                {arrival.lineNumber}
              </Text>

            </View>

            <View style={styles.destination}>

              <Text style={styles.destinationName}>
                {arrival.destinationName}
              </Text>

              <Text style={styles.arrivalTime}>
                {arrival.arrivalTime}
                {' · '}
                {arrival.arrivalAt.slice(8, 10)}.
                {arrival.arrivalAt.slice(5, 7)}
              </Text>

              {arrival.isTerminal && (
                <Text style={styles.terminal}>
                  Koniec trasy
                </Text>
              )}

            </View>

            <Text
              style={[
                styles.minutes,
                arrival.minutesUntilArrival <= 5 &&
                  styles.arrivingSoon,
              ]}>

              {arrival.minutesUntilArrival === 0
                    ? 'Teraz'
                    : arrival.minutesUntilArrival <= 60
                        ? `${arrival.minutesUntilArrival} min`
                        : arrival.arrivalTime}

            </Text>

          </Pressable>
        ))}

      </ScrollView>

      <View style={styles.footer}>

        <Text style={styles.scheduleInfo}>
          Według rozkładu jazdy
        </Text>

        <Pressable
          disabled={loading}
          onPress={() =>
            setRefreshCount(value => value + 1)
          }>

          <Text style={styles.refresh}>
            {loading ? 'Odświeżanie...' : 'Odśwież'}
          </Text>

        </Pressable>

      </View>

    </View>
  );
}

const styles = StyleSheet.create({
  container: {
    position: 'absolute',
    bottom: 20,
    left: 15,
    right: 15,
    maxHeight: '50%',
    backgroundColor: '#FFFFFF',
    padding: 16,
    borderRadius: 16,
    elevation: 5,
  },

  header: {
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'space-between',
    marginBottom: 12,
  },

  headerText: {
    flex: 1,
    marginRight: 10,
  },

  stopName: {
    fontSize: 18,
    fontWeight: '700',
    color: '#346699',
  },

  subtitle: {
    fontSize: 13,
    color: '#64748B',
    marginTop: 4,
  },

  close: {
    color: '#64748B',
    fontSize: 20,
    padding: 6,
  },

  arrivalsList: {
    flexShrink: 1,
    maxHeight: 280,
  },

  arrivalRow: {
    flexDirection: 'row',
    alignItems: 'center',
    paddingVertical: 12,
    borderBottomWidth: 1,
    borderBottomColor: '#E2E8F0',
    gap: 12,
  },

  lineBox: {
    backgroundColor: '#346699',
    minWidth: 42,
    height: 40,
    paddingHorizontal: 6,
    borderRadius: 8,
    alignItems: 'center',
    justifyContent: 'center',
  },

  lineNumber: {
    color: '#FFFFFF',
    fontSize: 17,
    fontWeight: '700',
  },

  destination: {
    flex: 1,
  },

  destinationName: {
    fontSize: 14,
    fontWeight: '600',
    color: '#1E293B',
  },

  arrivalTime: {
    fontSize: 13,
    color: '#64748B',
    marginTop: 4,
  },

  terminal: {
    fontSize: 12,
    color: '#64748B',
    marginTop: 3,
  },

  minutes: {
    fontSize: 14,
    fontWeight: '700',
    color: '#334155',
  },

  arrivingSoon: {
    color: '#16A34A',
  },

  footer: {
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'space-between',
    marginTop: 14,
  },

  scheduleInfo: {
    fontSize: 11,
    color: '#94A3B8',
  },

  refresh: {
    color: '#346699',
    fontWeight: '600',
    fontSize: 13,
  },

  loader: {
    marginVertical: 20,
  },

  empty: {
    color: '#64748B',
    textAlign: 'center',
    paddingVertical: 20,
  },

  error: {
    color: '#DC2626',
    marginVertical: 10,
  },
});
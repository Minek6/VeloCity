import React, {useEffect, useState} from 'react';

import {
  ActivityIndicator,
  FlatList,
  Pressable,
  StyleSheet,
  Text,
  View,
} from 'react-native';

import {styles} from '../styles/screens/ConnectionDetailsScreen.styles';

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

function formatActualTime(value: string): string {
  return new Date(value).toLocaleTimeString('pl-PL', {
    timeZone: 'Europe/Warsaw',
    hour: '2-digit',
    minute: '2-digit',
    hour12: false,
  });
}

function formatDelay(delay: number | null): string {
  if (delay === null) {
    return '';
  }

  if (delay > 0) {
    return `+${delay} min`;
  }

  return `${delay} min`;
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

              const showDeparture =
                isStart || index === 0;

              const plannedTime = showDeparture
                ? item.departureAt
                : item.arrivalAt;

              const actualTime = showDeparture
                ? item.actualDepartureAt
                : item.actualArrivalAt;

              const delay = showDeparture
                ? item.departureDelayMinutes
                : item.arrivalDelayMinutes;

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

                    {actualTime ? (
                      <>
                        {delay !== null && delay !== 0 && (
                          <Text style={styles.plannedTime}>
                            {formatTime(plannedTime)}
                          </Text>
                        )}

                        <Text style={styles.stopTime}>
                          {formatActualTime(actualTime)}
                        </Text>

                        <Text style={[
                          styles.delayText,
                          delay === null
                            ? styles.delayUnknown
                            : delay === 0
                              ? styles.delayOnTime
                              : delay > 0
                                ? styles.delayLate
                                : styles.delayEarly,
                        ]}>
                          {delay === null
                            ? 'Rzeczywisty'
                            : delay === 0
                              ? 'Punktualnie'
                              : formatDelay(delay)}
                        </Text>
                      </>
                    ) : (
                      <Text style={styles.stopTime}>
                        {formatTime(plannedTime)}
                      </Text>
                    )}

                    {!showDeparture &&
                      !isEnd &&
                      index < stops.length - 1 &&
                      (item.arrivalAt !== item.departureAt ||
                        item.actualDepartureAt !== null) && (

                        <Text style={styles.date}>
                          Odj. {item.actualDepartureAt
                            ? formatActualTime(item.actualDepartureAt)
                            : formatTime(item.departureAt)}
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
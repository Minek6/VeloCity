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

import {useIsFocused} from '@react-navigation/native';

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

type StopEventTimeProps = {
  label: string;
  plannedAt: string;
  actualAt: string | null;
  estimatedAt: string | null;
  delayMinutes: number | null;
  isInProgress: boolean;
};

function StopEventTime({
  label,
  plannedAt,
  actualAt,
  estimatedAt,
  delayMinutes,
  isInProgress,
}: StopEventTimeProps) {

  const planned = formatTime(plannedAt);

  const actual = actualAt
    ? formatActualTime(actualAt)
    : null;

  const estimated = estimatedAt
    ? formatTime(estimatedAt)
    : null;

  const displayedTime =
    actual ?? estimated ?? planned;

  return (
    <View style={styles.eventTime}>

      <Text style={styles.eventLabel}>
        {label}
      </Text>

      {displayedTime !== planned && (
        <Text style={styles.plannedTime}>
          {planned}
        </Text>
      )}

      <Text style={[
        styles.stopTime,
        !actual && estimated &&
          styles.estimatedTime,
      ]}>
        {displayedTime}
      </Text>

      {actual ? (
        <Text style={[
          styles.delayText,

          delayMinutes === null
            ? styles.delayUnknown
            : delayMinutes === 0
              ? styles.delayOnTime
              : delayMinutes > 0
                ? styles.delayLate
                : styles.delayEarly,
        ]}>
          {delayMinutes === null
            ? 'Rzeczywisty'
            : delayMinutes === 0
              ? 'Punktualnie'
              : formatDelay(delayMinutes)}
        </Text>

      ) : estimated ? (

        <Text style={styles.forecastLabel}>
          Prognoza
        </Text>

      ) : (

        <Text style={styles.eventLabel}>
          {isInProgress
            ? 'Plan – brak prognozy'
            : 'Planowany'}
        </Text>

      )}

    </View>
  );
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
  
  const isFocused = useIsFocused();

  const isPassenger = useAuthStore(
    state => state.user?.role === 'Passenger',
  );

  useEffect(() => {
    if (!isFocused) {
      return;
    }

    let active = true;
    let busy = false;

    setDetails(previous =>
      previous?.scheduledTripId === scheduledTripId &&
      previous?.serviceDate === serviceDate
        ? previous
        : null,
    );

    const loadDetails = async () => {
      if (busy || !active) {
        return;
      }

      busy = true;
      setLoading(true);

      try {
        const result =
          await apiService.getPassengerTripDetails(
            scheduledTripId,
            serviceDate,
          );

        if (active) {
          setDetails(result);
          setError(null);
        }
      } catch (err) {
        if (active) {
          setError(
            err instanceof Error
              ? err.message
              : 'Nie udało się odświeżyć szczegółów.',
          );
        }
      } finally {
        busy = false;

        if (active) {
          setLoading(false);
        }
      }
    };

    void loadDetails();

    const interval = setInterval(() => {
      void loadDetails();
    }, 15000);

    return () => {
      active = false;
      clearInterval(interval);
    };

  }, [
    scheduledTripId,
    serviceDate,
    retryCount,
    isFocused,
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
    isFocused &&
    !loading &&
    !error &&
    details?.scheduledTripId === scheduledTripId &&
    details?.serviceDate === serviceDate &&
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

      {loading && !details ? (

        <ActivityIndicator
          size="large"
          color="#346699"
          style={styles.loader}
        />

      ) : error && !details ? (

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

                {details.tripStatus === 'InProgress' && (
                  <View style={styles.liveStatus}>

                    <Text style={styles.liveStatusTitle}>
                      Realizacja w trakcie
                    </Text>

                    {details.lastRecordedDelayMinutes !== null && (
                      <Text style={[
                        styles.delayText,

                        details.lastRecordedDelayMinutes > 0
                          ? styles.delayLate
                          : details.lastRecordedDelayMinutes < 0
                            ? styles.delayEarly
                            : styles.delayOnTime,
                      ]}>
                        {details.lastRecordedDelayMinutes === 0
                          ? 'Ostatnie zdarzenie punktualnie'
                          : `Ostatnie opóźnienie: ${
                              formatDelay(
                                details.lastRecordedDelayMinutes,
                              )
                            }`}
                      </Text>
                    )}

                    <Text style={styles.date}>
                      {loading
                        ? 'Aktualizowanie danych...'
                        : 'Odświeżanie co 15 sekund'}
                    </Text>

                  </View>
                )}

                {error && (
                  <View style={styles.liveStatus}>
                    <Text style={styles.warning}>
                      Dane mogą być nieaktualne.
                      {'\n'}
                      {error}
                    </Text>

                    <Pressable
                      disabled={loading}
                      onPress={() =>
                        setRetryCount(value => value + 1)
                      }>
                      <Text style={styles.link}>
                        Odśwież ponownie
                      </Text>
                    </Pressable>
                  </View>
                )}

                {connection && (
                  <>
                    <Text style={styles.hours}>
                      {connection.departureTime}
                      {' → '}
                      {connection.arrivalTime}
                    </Text>

                    <Text style={styles.date}>
                      Godziny według rozkładu
                    </Text>

                    {journeyMatches &&
                      stops[fromIndex]?.estimatedDepartureAt &&
                      stops[toIndex]?.estimatedArrivalAt && (

                        <Text style={styles.journeyForecast}>
                          Prognoza: {
                            formatTime(
                              stops[fromIndex].estimatedDepartureAt!,
                            )
                          }
                          {' → '}
                          {
                            formatTime(
                              stops[toIndex].estimatedArrivalAt!,
                            )
                          }
                        </Text>

                    )}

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

              const isFirstStop = index === 0;

              const isLastStop =
                index === stops.length - 1;

              const isServed = isFirstStop
                ? item.actualDepartureAt !== null
                : isLastStop
                  ? item.actualArrivalAt !== null
                  : item.actualArrivalAt !== null &&
                    item.actualDepartureAt !== null;

              const isAtStop =
                !isFirstStop &&
                !isLastStop &&
                item.actualArrivalAt !== null &&
                item.actualDepartureAt === null;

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

                      isServed && styles.servedDot,

                      isAtStop && styles.currentStopDot,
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

                    {isServed && (
                      <Text style={styles.servedLabel}>
                        Obsłużony
                      </Text>
                    )}

                    {isAtStop && (
                      <Text style={styles.currentStopLabel}>
                        Na przystanku
                      </Text>
                    )}

                    {isLastStop && (
                      <Text style={styles.date}>
                        Przystanek końcowy
                      </Text>
                    )}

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

                    {!isFirstStop && (
                      <StopEventTime
                        label="Przyjazd"
                        plannedAt={item.arrivalAt}
                        actualAt={item.actualArrivalAt}
                        estimatedAt={item.estimatedArrivalAt}
                        delayMinutes={item.arrivalDelayMinutes}
                        isInProgress={
                          details.tripStatus === 'InProgress'
                        }
                      />
                    )}

                    {!isLastStop && (
                      <StopEventTime
                        label="Odjazd"
                        plannedAt={item.departureAt}
                        actualAt={item.actualDepartureAt}
                        estimatedAt={item.estimatedDepartureAt}
                        delayMinutes={item.departureDelayMinutes}
                        isInProgress={
                          details.tripStatus === 'InProgress'
                        }
                      />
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
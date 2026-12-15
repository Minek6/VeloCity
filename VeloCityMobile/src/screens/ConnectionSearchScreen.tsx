import React, {useEffect, useState} from 'react';

import {
  ActivityIndicator,
  Alert,
  FlatList,
  Pressable,
  StyleSheet,
  Text,
  TextInput,
  View,
} from 'react-native';

import {
  SafeAreaView,
} from 'react-native-safe-area-context';

import {styles} from '../styles/screens/ConnectionSearchScreen.styles';

import apiService from '../api/apiService';
import StopPicker from '../components/StopPicker';

import type {
  ConnectionStop,
  SelectedConnection,
} from '../types/connections';

type Props = {
  onSelectConnection?: (
    connection: SelectedConnection,
  ) => void;
};

type PickerType = 'from' | 'to' | null;

function formatDate(date: Date): string {
  const year = date.getFullYear();
  const month = String(date.getMonth() + 1)
    .padStart(2, '0');
  const day = String(date.getDate())
    .padStart(2, '0');

  return `${year}-${month}-${day}`;
}

function formatTime(date: Date): string {
  const hours = String(date.getHours())
    .padStart(2, '0');
  const minutes = String(date.getMinutes())
    .padStart(2, '0');

  return `${hours}:${minutes}`;
}

function isValidDate(value: string): boolean {
  if (!/^\d{4}-\d{2}-\d{2}$/.test(value)) {
    return false;
  }

  const date = new Date(`${value}T00:00:00`);

  return (
    !Number.isNaN(date.getTime()) &&
    formatDate(date) === value
  );
}

function isValidTime(value: string): boolean {
  return /^([01]\d|2[0-3]):[0-5]\d$/.test(value);
}

export default function ConnectionSearchScreen({
  onSelectConnection,
}: Props) {
  const [stops, setStops] =
    useState<ConnectionStop[]>([]);

  const [fromStop, setFromStop] =
    useState<ConnectionStop | null>(null);

  const [toStop, setToStop] =
    useState<ConnectionStop | null>(null);

  const [picker, setPicker] =
    useState<PickerType>(null);

  const [date, setDate] = useState(
    () => formatDate(new Date()),
  );

  const [time, setTime] = useState(
    () => formatTime(new Date()),
  );

  const [connections, setConnections] =
    useState<SelectedConnection[]>([]);

  const [loadingStops, setLoadingStops] =
    useState(true);

  const [loading, setLoading] = useState(false);

  const [searched, setSearched] = useState(false);

  const [stopsError, setStopsError] =
    useState<string | null>(null);

  const [retryCount, setRetryCount] = useState(0);

  useEffect(() => {
    let active = true;

    const loadStops = async () => {
      setLoadingStops(true);
      setStopsError(null);

      try {
        const result =
          await apiService.getConnectionStops();

        if (active) {
          setStops(result);
        }
      } catch (error) {
        if (active) {
          setStopsError(
            error instanceof Error
              ? error.message
              : 'Nie udało się pobrać przystanków.',
          );
        }
      } finally {
        if (active) {
          setLoadingStops(false);
        }
      }
    };

    loadStops();

    return () => {
      active = false;
    };
  }, [retryCount]);

    const resetResults = () => {
    setConnections([]);
    setSearched(false);
  };

  const selectStop = (stop: ConnectionStop) => {
    if (picker === 'from') {
      setFromStop(stop);
    } else if (picker === 'to') {
      setToStop(stop);
    }

    setPicker(null);
    resetResults();
  };

  const swapStops = () => {
    setFromStop(toStop);
    setToStop(fromStop);
    resetResults();
  };

  const setNow = () => {
    const now = new Date();

    setDate(formatDate(now));
    setTime(formatTime(now));

    resetResults();
  };

  const search = async () => {
    if (loading) {
      return;
    }

    if (!fromStop || !toStop) {
      Alert.alert(
        'Błąd',
        'Wybierz oba przystanki.',
      );
      return;
    }

    if (fromStop.id === toStop.id) {
      Alert.alert(
        'Błąd',
        'Wybierz dwa różne przystanki.',
      );
      return;
    }

    if (!isValidDate(date)) {
      Alert.alert(
        'Błąd',
        'Podaj datę w formacie RRRR-MM-DD.',
      );
      return;
    }

    if (!isValidTime(time)) {
      Alert.alert(
        'Błąd',
        'Podaj godzinę w formacie GG:MM.',
      );
      return;
    }

    setLoading(true);
    resetResults();

    try {
      const response =
        await apiService.searchConnections(
          fromStop.id,
          toStop.id,
          date,
          time,
        );

      setConnections(response.connections);
      setSearched(true);
    } catch (error) {
      Alert.alert(
        'Błąd wyszukiwania',
        error instanceof Error
          ? error.message
          : 'Nie udało się pobrać połączeń.',
      );
    } finally {
      setLoading(false);
    }
  };

    return (
    <SafeAreaView style={styles.container}>

      <FlatList
        data={connections}
        keyboardShouldPersistTaps="handled"
        contentContainerStyle={styles.content}
        keyExtractor={(item, index) =>
          `${item.scheduledTripId}-${item.serviceDate}-${index}`
        }

        ListHeaderComponent={
          <View>

            <Text style={styles.title}>
              Wyszukaj połączenie
            </Text>

            <Text style={styles.subtitle}>
              Zaplanuj swoją podróż
            </Text>

            {loadingStops && (
              <ActivityIndicator size="large" />
            )}

            {stopsError && (
              <View>
                <Text style={styles.error}>
                  {stopsError}
                </Text>

                <Pressable
                  style={styles.secondaryButton}
                  onPress={() =>
                    setRetryCount(value => value + 1)
                  }>
                  <Text>Spróbuj ponownie</Text>
                </Pressable>
              </View>
            )}

            <Text style={styles.label}>
              Przystanek początkowy
            </Text>

            <Pressable
              style={styles.stopButton}
              disabled={loading || loadingStops}
              onPress={() => setPicker('from')}>

              <Text style={styles.stopText}>
                {fromStop?.name ??
                  'Wybierz przystanek'}
              </Text>

            </Pressable>

            <Pressable
              style={styles.swapButton}
              disabled={loading}
              onPress={swapStops}>

              <Text style={styles.link}>
                ⇅ Zamień przystanki
              </Text>

            </Pressable>

            <Text style={styles.label}>
              Przystanek docelowy
            </Text>

            <Pressable
              style={styles.stopButton}
              disabled={loading || loadingStops}
              onPress={() => setPicker('to')}>

              <Text style={styles.stopText}>
                {toStop?.name ??
                  'Wybierz przystanek'}
              </Text>

            </Pressable>

            <View style={styles.dateTimeRow}>

              <View style={styles.dateField}>

                <Text style={styles.label}>
                  Data podróży
                </Text>

                <TextInput
                  style={styles.input}
                  value={date}
                  editable={!loading}
                  maxLength={10}
                  placeholder="RRRR-MM-DD"
                  onChangeText={value => {
                    setDate(value);
                    resetResults();
                  }}
                />

              </View>

              <View style={styles.timeField}>

                <Text style={styles.label}>
                  Godzina
                </Text>

                <TextInput
                  style={styles.input}
                  value={time}
                  editable={!loading}
                  maxLength={5}
                  placeholder="GG:MM"
                  onChangeText={value => {
                    setTime(value);
                    resetResults();
                  }}
                />

              </View>

            </View>

            <Pressable
              style={styles.secondaryButton}
              disabled={loading}
              onPress={setNow}>

              <Text style={styles.link}>
                Ustaw aktualną datę i godzinę
              </Text>

            </Pressable>

            <Pressable
              style={[
                styles.searchButton,
                (loading || loadingStops ||
                  !fromStop || !toStop) &&
                  styles.disabledButton,
              ]}
              disabled={
                loading ||
                loadingStops ||
                !fromStop ||
                !toStop
              }
              onPress={search}>

              <Text style={styles.searchText}>
                Szukaj połączeń
              </Text>

            </Pressable>

            {loading && (
              <ActivityIndicator size="large" />
            )}

            {searched && (
              <Text style={styles.resultsTitle}>
                Znalezione połączenia:{' '}
                {connections.length}
              </Text>
            )}

          </View>
        }

        ListEmptyComponent={
          searched ? (
            <Text style={styles.empty}>
              Brak połączeń dla wybranych
              przystanków, daty i godziny.
            </Text>
          ) : null
        }

        renderItem={({item}) => (
          <Pressable
            style={styles.card}
            disabled={!onSelectConnection}
            onPress={() =>
              onSelectConnection?.(item)
            }>

            <View style={styles.cardHeader}>

              <Text style={styles.line}>
                Linia {item.lineNumber}
              </Text>

              <Text style={styles.duration}>
                {Math.round(item.durationMinutes)} min
              </Text>

            </View>

            <Text style={styles.hours}>
              {item.departureTime}
              {' → '}
              {item.arrivalTime}
            </Text>

            {item.departurePendingAfterPlan && (
              <Text style={styles.departurePending}>
                Planowana godzina minęła.
                Nie odnotowano jeszcze odjazdu.
              </Text>
            )}

            <Text style={styles.route}>
              {item.fromStopName}
              {' → '}
              {item.toStopName}
            </Text>

            <Text style={styles.routeName}>
              {item.routeName}
            </Text>

            {item.arrivalAt.slice(0, 10) !==
              item.departureAt.slice(0, 10) && (
                <Text style={styles.routeName}>
                  Przyjazd: {item.arrivalAt.slice(0, 10)}
                </Text>
            )}

            <Text style={styles.direct}>
              Połączenie bezpośrednie
            </Text>

            {onSelectConnection && (
              <Text style={styles.select}>
                Wybierz połączenie
              </Text>
            )}

          </Pressable>
        )}
      />

      <StopPicker
        visible={picker !== null}
        title={
          picker === 'from'
            ? 'Przystanek początkowy'
            : 'Przystanek docelowy'
        }
        stops={stops}
        selectedId={
          picker === 'from'
            ? fromStop?.id
            : toStop?.id
        }
        onSelect={selectStop}
        onClose={() => setPicker(null)}
      />

    </SafeAreaView>
  );
}
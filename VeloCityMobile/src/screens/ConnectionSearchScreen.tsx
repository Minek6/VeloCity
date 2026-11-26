import React, {useEffect, useState} from 'react';

import {
  ActivityIndicator,
  Alert,
  FlatList,
  Pressable,
  SafeAreaView,
  StyleSheet,
  Text,
  TextInput,
  View,
} from 'react-native';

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

const styles = StyleSheet.create({
  container: {
    flex: 1,
    backgroundColor: '#F5F7FA',
  },
  content: {
    padding: 16,
    paddingBottom: 30,
  },
  title: {
    fontSize: 24,
    fontWeight: '700',
    color: '#172033',
  },
  subtitle: {
    color: '#64748B',
    marginTop: 4,
    marginBottom: 20,
  },
  label: {
    fontSize: 14,
    fontWeight: '600',
    color: '#334155',
    marginBottom: 6,
  },
  stopButton: {
    backgroundColor: '#FFFFFF',
    padding: 16,
    borderRadius: 12,
    borderWidth: 1,
    borderColor: '#CBD5E1',
    marginBottom: 12,
  },
  stopText: {
    fontSize: 16,
    color: '#172033',
    fontWeight: '500',
  },
  swapButton: {
    alignSelf: 'center',
    marginBottom: 14,
  },
  link: {
    color: '#1769E0',
    fontWeight: '600',
  },
  dateTimeRow: {
    flexDirection: 'row',
    gap: 12,
    marginTop: 8,
  },
  dateField: {
    flex: 2,
  },
  timeField: {
    flex: 1,
  },
  input: {
    backgroundColor: '#FFFFFF',
    borderWidth: 1,
    borderColor: '#CBD5E1',
    borderRadius: 12,
    padding: 13,
    fontSize: 16,
    color: '#172033',
  },
  secondaryButton: {
    padding: 14,
    alignItems: 'center',
  },
  searchButton: {
    backgroundColor: '#1769E0',
    padding: 16,
    borderRadius: 12,
    alignItems: 'center',
    marginVertical: 12,
  },
  disabledButton: {
    opacity: 0.5,
  },
  searchText: {
    color: '#FFFFFF',
    fontWeight: '700',
    fontSize: 16,
  },
  resultsTitle: {
    fontSize: 17,
    fontWeight: '700',
    color: '#172033',
    marginVertical: 12,
  },
  card: {
    backgroundColor: '#FFFFFF',
    borderRadius: 12,
    padding: 16,
    marginBottom: 12,
    borderWidth: 1,
    borderColor: '#E2E8F0',
  },
  cardHeader: {
    flexDirection: 'row',
    justifyContent: 'space-between',
  },
  line: {
    fontWeight: '700',
    color: '#1769E0',
    fontSize: 16,
  },
  duration: {
    color: '#64748B',
  },
  hours: {
    fontSize: 24,
    fontWeight: '700',
    color: '#172033',
    marginVertical: 10,
  },
  route: {
    color: '#334155',
    fontSize: 14,
  },
  routeName: {
    color: '#64748B',
    marginTop: 6,
    fontSize: 12,
  },
  direct: {
    color: '#15803D',
    marginTop: 10,
    fontWeight: '500',
  },
  select: {
    color: '#1769E0',
    fontWeight: '700',
    marginTop: 12,
  },
  empty: {
    color: '#64748B',
    textAlign: 'center',
    marginTop: 16,
  },
  error: {
    color: '#DC2626',
    marginVertical: 10,
  },
});
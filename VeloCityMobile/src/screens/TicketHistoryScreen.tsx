import React, {
  useCallback,
  useRef,
  useState,
} from 'react';

import {
  ActivityIndicator,
  FlatList,
  TouchableOpacity,
  StyleSheet,
  Text,
  View,
} from 'react-native';

import {useFocusEffect} from '@react-navigation/native';
import {SafeAreaView} from 'react-native-safe-area-context';

import apiService from '../api/apiService';
import TicketConnectionDetails from '../components/TicketConnectionDetails';
import type {TicketDto} from '../types/ticket';

type TicketStatus =
  | 'purchased'
  | 'active'
  | 'expired'
  | 'inactive'
  | 'cancelled'
  | 'refunded';

type TicketFilter = 'all' | TicketStatus;

const FILTERS: {
  label: string;
  value: TicketFilter;
}[] = [
  {label: 'Wszystkie', value: 'all'},
  {label: 'Do aktywacji', value: 'purchased'},
  {label: 'Aktywne', value: 'active'},
  {label: 'Wygasłe', value: 'expired'},
  {label: 'Anulowane', value: 'cancelled'},
  {label: 'Zwrócone', value: 'refunded'},
];

const STATUS_LABELS: Record<TicketStatus, string> = {
  purchased: 'Oczekuje na aktywację',
  active: 'Aktywny',
  expired: 'Wygasły',
  inactive: 'Nieaktywny',
  cancelled: 'Anulowany',
  refunded: 'Anulowany - zwrócono środki',
};

const STATUS_COLORS: Record<TicketStatus, string> = {
  purchased: '#D97706',
  active: '#16A34A',
  expired: '#64748B',
  inactive: '#64748B',
  cancelled: '#DC2626',
  refunded: '#DC2626',
};

function getTicketStatus(ticket: TicketDto): TicketStatus {
  const now = Date.now();

  if (ticket.isRefunded) {
    return 'refunded';
  }

  if (ticket.isTripCancelled) {
    return 'cancelled';
  }

  if (
    ticket.isExpired ||
    (ticket.validTo &&
      new Date(ticket.validTo).getTime() <= now)
  ) {
    return 'expired';
  }

  if (!ticket.isValidated) {
    return 'purchased';
  }

  if (
    ticket.validFrom &&
    ticket.validTo &&
    new Date(ticket.validFrom).getTime() <= now &&
    new Date(ticket.validTo).getTime() > now
  ) {
    return 'active';
  }

  return 'inactive';
}

function formatDate(value: string): string {
  return new Date(value).toLocaleString('pl-PL', {
    timeZone: 'Europe/Warsaw',
    day: '2-digit',
    month: '2-digit',
    year: 'numeric',
    hour: '2-digit',
    minute: '2-digit',
  });

  
}

const TicketHistoryScreen = () => {
  const [tickets, setTickets] = useState<TicketDto[]>([]);

  const [filter, setFilter] =
    useState<TicketFilter>('all');

  const [page, setPage] = useState(0);

  const [hasNextPage, setHasNextPage] =
    useState(false);

  const [loadingPage, setLoadingPage] =
    useState<number | null>(null);

  const [error, setError] = useState<{
    message: string;
    page: number;
  } | null>(null);

  const isLoadingRef = useRef(false);
  const requestIdRef = useRef(0);

  const loadTickets = useCallback(
    async (pageNumber: number) => {
      if (isLoadingRef.current) {
        return;
      }

      isLoadingRef.current = true;

      const requestId = ++requestIdRef.current;

      setLoadingPage(pageNumber);
      setError(null);

      try {
        const response =
          await apiService.getTicketHistory(
            pageNumber,
            20,
          );

        if (requestId !== requestIdRef.current) {
          return;
        }

        setTickets(previous => {
          if (pageNumber === 1) {
            return response.items;
          }

          const existingIds = new Set(
            previous.map(ticket => ticket.id),
          );

          return [
            ...previous,
            ...response.items.filter(
              ticket => !existingIds.has(ticket.id),
            ),
          ];
        });

        setPage(response.pageNumber);
        setHasNextPage(response.hasNextPage);

      } catch (err) {
        if (requestId === requestIdRef.current) {
          setError({
            message:
              err instanceof Error
                ? err.message
                : 'Nie udało się pobrać historii biletów.',
            page: pageNumber,
          });
        }
      } finally {
        if (requestId === requestIdRef.current) {
          isLoadingRef.current = false;
          setLoadingPage(null);
        }
      }
    },
    [],
  );

  useFocusEffect(
    useCallback(() => {
      void loadTickets(1);

      return () => {
        requestIdRef.current++;
        isLoadingRef.current = false;
      };
    }, [loadTickets]),
  );

  const filteredTickets = tickets.filter(ticket =>
    filter === 'all' ||
    getTicketStatus(ticket) === filter,
  );

    const renderTicket = ({item}: {item: TicketDto}) => {
    const status = getTicketStatus(item);

    return (
      <View style={styles.card}>

        <View style={styles.cardHeader}>

          <Text style={styles.ticketName}>
            {item.ticketTypeName}
          </Text>

          <Text style={styles.price}>
            {item.price.toFixed(2)} zł
          </Text>

        </View>

        <Text
          style={[
            styles.status,
            {color: STATUS_COLORS[status]},
          ]}>
          {STATUS_LABELS[status]}
        </Text>

        <TicketConnectionDetails ticket={item} />

        {item.isRefunded && (
          <View style={styles.refundContainer}>

            <Text style={styles.refundTitle}>
              Zwrócono środki do portfela
            </Text>

            {item.refundAmount != null && (
              <Text style={styles.refundAmount}>
                +{item.refundAmount.toFixed(2)} zł
              </Text>
            )}

            {item.refundedAt && (
              <Text style={styles.detail}>
                Data zwrotu: {formatDate(item.refundedAt)}
              </Text>
            )}

          </View>
        )}

        {item.isTripCancelled && !item.isRefunded && (
          <View style={styles.cancelledContainer}>
            <Text style={styles.cancelledText}>
              Realizacja kursu została anulowana.
            </Text>
          </View>
        )}

        <View style={styles.separator} />

        <Text style={styles.detail}>
          Numer biletu: Velo-{item.id}
        </Text>

        <Text style={styles.detail}>
          Kupiono: {formatDate(item.purchasedAt)}
        </Text>

        {item.validFrom && (
          <Text style={styles.detail}>
            Aktywowano: {formatDate(item.validFrom)}
          </Text>
        )}

        {item.validTo && (
          <Text style={styles.detail}>
            Ważność taryfowa do: {formatDate(item.validTo)}
          </Text>
        )}

        {item.vehicleId != null && (
          <Text style={styles.detail}>
            Pojazd: #{item.vehicleId}
          </Text>
        )}

      </View>
    );
  };

    return (
    <SafeAreaView
      style={styles.container}
      edges={['bottom', 'left', 'right']}>

      <View style={styles.header}>

        <Text style={styles.title}>
          Moje bilety
        </Text>

        <Text style={styles.subtitle}>
          Przeglądaj historię zakupionych biletów
        </Text>

        <View style={styles.filters}>

          {FILTERS.map(item => (
            <TouchableOpacity
              key={item.value}
              style={[
                styles.filterButton,
                filter === item.value &&
                  styles.selectedFilter,
              ]}
              onPress={() => setFilter(item.value)}>

              <Text
                style={[
                  styles.filterText,
                  filter === item.value &&
                    styles.selectedFilterText,
                ]}>
                {item.label}
              </Text>

            </TouchableOpacity>
          ))}

        </View>

      </View>

      {error && (
        <View style={styles.errorContainer}>

          <Text style={styles.errorText}>
            {error.message}
          </Text>

          <TouchableOpacity
            onPress={() => loadTickets(error.page)}>

            <Text style={styles.retryText}>
              Spróbuj ponownie
            </Text>

          </TouchableOpacity>

        </View>
      )}

      <FlatList
        data={filteredTickets}
        renderItem={renderTicket}
        keyExtractor={item => String(item.id)}

        contentContainerStyle={styles.listContent}
        showsVerticalScrollIndicator={false}

        refreshing={loadingPage === 1}
        onRefresh={() => loadTickets(1)}

        ListEmptyComponent={
          loadingPage !== null || error ? null : (
            <Text style={styles.emptyText}>
              {hasNextPage
                ? 'Brak pasujących biletów w pobranych wynikach.'
                : 'Brak biletów dla wybranego filtra.'}
            </Text>
          )
        }

        ListFooterComponent={
          loadingPage !== null && loadingPage > 1 ? (
            <ActivityIndicator
              color="#346699"
              style={styles.loader}
            />
          ) : hasNextPage && !error && loadingPage === null ? (
            <TouchableOpacity
              style={styles.loadMoreButton}
              onPress={() => loadTickets(page + 1)}>

              <Text style={styles.loadMoreText}>
                Pokaż więcej biletów
              </Text>

            </TouchableOpacity>
          ) : null
        }
      />

    </SafeAreaView>
  );
};

const styles = StyleSheet.create({
  container: {
    flex: 1,
    backgroundColor: '#F5F7FA',
  },
  header: {
    padding: 16,
    paddingBottom: 8,
  },
  title: {
    fontSize: 24,
    fontWeight: '700',
    color: '#1A1C1E',
  },
  subtitle: {
    fontSize: 14,
    color: '#64748B',
    marginTop: 6,
    marginBottom: 16,
  },
  filters: {
    flexDirection: 'row',
    flexWrap: 'wrap',
    gap: 8,
  },
  filterButton: {
    backgroundColor: '#FFFFFF',
    borderWidth: 1,
    borderColor: '#DCE3EB',
    paddingHorizontal: 12,
    paddingVertical: 10,
    borderRadius: 10,
  },
  selectedFilter: {
    backgroundColor: '#346699',
    borderColor: '#346699',
  },
  filterText: {
    fontSize: 13,
    fontWeight: '600',
    color: '#334155',
  },
  selectedFilterText: {
    color: '#FFFFFF',
  },
  listContent: {
    padding: 16,
    paddingBottom: 30,
  },
  card: {
    backgroundColor: '#FFFFFF',
    borderRadius: 14,
    padding: 16,
    marginBottom: 12,
    borderWidth: 1,
    borderColor: '#E1E8EF',
    elevation: 2,
  },
  cardHeader: {
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'space-between',
    gap: 12,
  },
  ticketName: {
    flex: 1,
    fontSize: 17,
    fontWeight: '700',
    color: '#1A1C1E',
  },
  price: {
    fontSize: 17,
    fontWeight: '700',
    color: '#346699',
  },
  status: {
    fontSize: 14,
    fontWeight: '600',
    marginTop: 8,
    marginBottom: 12,
  },
  separator: {
    height: 1,
    backgroundColor: '#E2E8F0',
    marginVertical: 12,
  },
  detail: {
    fontSize: 13,
    color: '#64748B',
    marginBottom: 6,
  },
  emptyText: {
    textAlign: 'center',
    color: '#64748B',
    marginTop: 30,
  },
  loader: {
    marginVertical: 20,
  },
  loadMoreButton: {
    backgroundColor: '#FFFFFF',
    borderWidth: 1,
    borderColor: '#346699',
    padding: 14,
    borderRadius: 12,
    alignItems: 'center',
  },
  loadMoreText: {
    color: '#346699',
    fontWeight: '600',
  },
  errorContainer: {
    backgroundColor: '#FEE2E2',
    marginHorizontal: 16,
    padding: 12,
    borderRadius: 10,
  },
  errorText: {
    color: '#B91C1C',
  },
  retryText: {
    color: '#346699',
    fontWeight: '600',
    marginTop: 10,
  },
  refundContainer: {
    backgroundColor: '#DCFCE7',
    borderRadius: 10,
    padding: 12,
    marginTop: 8,
  },

  refundTitle: {
    color: '#166534',
    fontSize: 14,
    fontWeight: '600',
  },

  refundAmount: {
    color: '#15803D',
    fontSize: 22,
    fontWeight: '700',
    marginVertical: 6,
  },

  cancelledContainer: {
    backgroundColor: '#FEE2E2',
    borderRadius: 10,
    padding: 12,
    marginTop: 8,
  },

  cancelledText: {
    color: '#B91C1C',
    fontSize: 14,
  },
});

export default TicketHistoryScreen;
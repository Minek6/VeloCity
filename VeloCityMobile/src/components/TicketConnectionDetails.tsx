
import React from 'react';
import {View, Text, StyleSheet} from 'react-native';
import type {TicketDto} from '../types/ticket';

type Props = {
  ticket: TicketDto;
};

export default function TicketConnectionDetails({ticket}: Props) {
  if (!ticket.scheduledTripId) {
    return null;
  }

  const formatTime = (value?: string | null) =>
    value ? value.substring(0, 5) : '--:--';

  const formatDate = (value?: string | null) => {
    if (!value) return 'Brak daty';

    const [year, month, day] = value.substring(0, 10).split('-');
    return `${day}.${month}.${year}`;
  };

  return (
    <View style={styles.container}>
      <Text style={styles.title}>
        Linia {ticket.lineNumber ?? '?'}
      </Text>

      <Text style={styles.hours}>
        {formatTime(ticket.departureTime)}
        {' → '}
        {formatTime(ticket.arrivalTime)}
      </Text>

      <Text style={styles.stop}>
        ● {ticket.startStopName ?? 'Nieznany przystanek'}
      </Text>

      <Text style={styles.arrow}>↓</Text>

      <Text style={styles.stop}>
        ● {ticket.endStopName ?? 'Nieznany przystanek'}
      </Text>

      <Text style={styles.date}>
        Data przejazdu: {formatDate(ticket.serviceDate)}
      </Text>

      <Text style={styles.demo}>
        Rozkład demonstracyjny
      </Text>

      <Text style={styles.run}>
        Kurs MPK: {ticket.externalRunId ?? '—'}
      </Text>
    </View>
  );
}

const styles = StyleSheet.create({
  container: {
    backgroundColor: '#EBF1F8',
    borderRadius: 12,
    padding: 14,
    marginTop: 12,
    marginBottom: 12,
    width: '100%',
  },
  title: {
    fontSize: 18,
    fontWeight: '700',
    color: '#346699',
  },
  hours: {
    fontSize: 23,
    fontWeight: '800',
    color: '#172033',
    marginVertical: 10,
  },
  stop: {
    fontSize: 14,
    color: '#334155',
  },
  arrow: {
    fontSize: 18,
    color: '#64748B',
    marginLeft: 4,
  },
  date: {
    fontSize: 13,
    color: '#334155',
    marginTop: 12,
  },
  demo: {
    fontSize: 12,
    color: '#64748B',
    marginTop: 6,
    fontStyle: 'italic',
  },
  run: {
    fontSize: 11,
    color: '#64748B',
    marginTop: 6,
  },
});

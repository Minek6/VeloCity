import React from 'react';
import {View, Text, StyleSheet} from 'react-native';
import type {TicketDto} from '../types/ticket';
import {styles} from '../styles/components/TicketConnectionDetails.styles';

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

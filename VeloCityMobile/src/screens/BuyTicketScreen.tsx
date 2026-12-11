import React, { useState, useEffect } from 'react';
import { View, Text, StyleSheet, TouchableOpacity, ScrollView, Alert, ActivityIndicator, FlatList } from 'react-native';
import {styles} from '../styles/screens/BuyTicketScreen.styles';
import { SafeAreaView } from 'react-native-safe-area-context';
import apiService from '../api/apiService';
import LoadingOverlay from '../components/LoadingOverlay';
import { translateApiError } from '../utils/errorTranslator';
import type { TicketTypeDto } from '../types/ticket';

interface PurchaseTicketCommand {
  ticketTypeId: number;
}

const BuyTicketScreen = () => {
  const [tickets, setTickets] = useState<TicketTypeDto[]>([]);
  const [isLoading, setIsLoading] = useState<boolean>(true);
  const [isPurchasing, setIsPurchasing] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    fetchTicketTypes();
  }, []);

  const fetchTicketTypes = async () => {
    try {
      setError(null);
      setIsLoading(true);
      const response = await apiService.getTicketTypes();
      setTickets(response);
    } catch (err: any) {
      setError(translateApiError(err.message));
      console.error('Błąd podczas pobierania typów biletów:', err);
    } finally {
      setIsLoading(false);
    }
  };

  const handlePurchaseTicket = async (ticketTypeId: number, ticketName: string, price: number) => {
    setIsPurchasing(true);
    setError(null);

    try {
      const command: PurchaseTicketCommand = {
        ticketTypeId: ticketTypeId,
      };

      await apiService.purchaseTicket(command);
      
      Alert.alert(
        'Sukces! ✅',
        `Bilet "${ticketName}" za ${price.toFixed(2)} PLN został kupiony!\n\nBilet jest gotowy do aktywacji.`,
        [{ text: 'OK', onPress: () => {} }]
      );
    } catch (err: any) {
      setError(translateApiError(err.message));
      Alert.alert(
        'Błąd',
        translateApiError(err.message),
        [{ text: 'OK' }]
      );
    } finally {
      setIsPurchasing(false);
    }
  };

  const formatDuration = (minutes: number): string => {
    if (minutes < 60) return `${minutes} min`;
    if (minutes === 60) return '1 godzina';
    if (minutes === 1440) return '1 dzień';
    const hours = minutes / 60;
    return `${hours} godzin`;
  };

  const renderTicketCard = ({ item }: { item: TicketTypeDto }) => (
    <View style={styles.ticketCard}>
      <View style={styles.ticketHeader}>
        <Text style={styles.ticketName}>{item.name}</Text>
        <Text style={styles.ticketPrice}>{item.price.toFixed(2)} PLN</Text>
      </View>

      <View style={styles.ticketDetails}>
        <View style={styles.detailRow}>
          <Text style={styles.detailLabel}>⏱️ Czas ważności:</Text>
          <Text style={styles.detailValue}>{formatDuration(item.durationInMinutes)}</Text>
        </View>
        <View style={styles.detailRow}>
          <Text style={styles.detailLabel}>🗺️ Strefy:</Text>
          <Text style={styles.detailValue}>{item.zoneLimit} {item.zoneLimit === 1 ? 'strefa' : 'strefy'}</Text>
        </View>
      </View>

      <TouchableOpacity
        style={styles.buyButton}
        onPress={() => handlePurchaseTicket(item.id, item.name, item.price)}
        disabled={isPurchasing}
      >
        <Text style={styles.buyButtonText}>
          {isPurchasing ? 'Przetwarzanie...' : '🎫 Kup bilet'}
        </Text>
      </TouchableOpacity>
    </View>
  );

  if (isLoading) {
    return (
      <SafeAreaView style={styles.container}>
        <View style={styles.centerContainer}>
          <ActivityIndicator size="large" color="#346699" />
          <Text style={styles.loadingText}>Ładowanie biletów...</Text>
        </View>
      </SafeAreaView>
    );
  }

  return (
    <SafeAreaView style={styles.container} edges={['top', 'left', 'right']}>
      <ScrollView contentContainerStyle={styles.scrollContent} showsVerticalScrollIndicator={false}>
        <View style={styles.header}>
          <Text style={styles.headerTitle}>Kup bilet</Text>
          <Text style={styles.headerSubtitle}>Wybierz najlepszy bilet dla siebie</Text>
        </View>

        {error && (
          <View style={styles.errorContainer}>
            <Text style={styles.errorText}>{error}</Text>
          </View>
        )}

        {tickets.length > 0 ? (
          <FlatList
            data={tickets}
            renderItem={renderTicketCard}
            keyExtractor={(item) => item.id.toString()}
            scrollEnabled={false}
            contentContainerStyle={styles.listContent}
          />
        ) : (
          <View style={styles.emptyContainer}>
            <Text style={styles.emptyText}>Brak dostępnych biletów.</Text>
          </View>
        )}
      </ScrollView>

      <LoadingOverlay visible={isPurchasing} />
    </SafeAreaView>
  );
};

export default BuyTicketScreen;

import React, { useState, useCallback } from 'react';
import {
  StyleSheet,
  View,
  Text,
  TextInput,
  TouchableOpacity,
  ScrollView,
  Alert,
} from 'react-native';
import {styles} from '../styles/screens/WalletScreen.styles';
import { useFocusEffect } from '@react-navigation/native';

import apiService from '../api/apiService';
import LoadingOverlay from '../components/LoadingOverlay';
import { translateApiError } from '../utils/errorTranslator';
import type { PaymentMethod, TopUpBalanceCommand } from '../types';

const PAYMENT_METHODS: { id: PaymentMethod; name: string; icon: string }[] = [
  { id: 'Card', name: 'Karta płatnicza', icon: '💳' },
  { id: 'PayPal', name: 'PayPal', icon: '🅿️' },
];

const PRESET_AMOUNTS = [10, 20, 50, 100];

const WalletScreen = () => {
  const [balance, setBalance] = useState<number>(0);
  const [amountInput, setAmountInput] = useState<string>('');

  const [selectedMethod, setSelectedMethod] = useState<PaymentMethod>('Card');
  
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useFocusEffect(
    useCallback(() => {
      fetchBalance();
    }, [])
  );

  const fetchBalance = async () => {
    try {
      setError(null);
      const response = await apiService.getBalance();
      setBalance(response.balance);
    } catch (err: any) {
      setError(translateApiError(err.message));
    }
  };

  const handleTopUp = async () => {
    const amountToTopUp = parseFloat(amountInput.replace(',', '.'));

    if (isNaN(amountToTopUp) || amountToTopUp <= 0) {
      setError('Wpisz poprawną kwotę doładowania.');
      return;
    }

    setIsLoading(true);
    setError(null);

    try {
      const command: TopUpBalanceCommand = {
        amount: amountToTopUp,
        paymentMethod: selectedMethod,
        currency: 'PLN',
      };

      await apiService.topUp(command);
      
      Alert.alert('Sukces!', `Konto zostało zasilone kwotą ${amountToTopUp.toFixed(2)} PLN.`);
      setAmountInput('');
      await fetchBalance();

    } catch (err: any) {
      setError(translateApiError(err.message));
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <View style={styles.container}>
      <ScrollView contentContainerStyle={styles.scrollContent} showsVerticalScrollIndicator={false}>
        
        <View style={styles.balanceCard}>
          <Text style={styles.balanceLabel}>Dostępne środki</Text>
          <Text style={styles.balanceValue}>{balance.toFixed(2)} PLN</Text>
        </View>

        {error && (
          <View style={styles.errorContainer}>
            <Text style={styles.errorText}>{error}</Text>
          </View>
        )}

        <Text style={styles.sectionTitle}>Doładuj konto</Text>
        
        <View style={styles.amountContainer}>
          <TextInput
            style={styles.amountInput}
            placeholder="Wpisz kwotę (np. 15.50)"
            placeholderTextColor="#999"
            keyboardType="numeric"
            value={amountInput}
            onChangeText={text => {
              setAmountInput(text);
              setError(null);
            }}
          />
          <Text style={styles.currencyLabel}>PLN</Text>
        </View>

        <View style={styles.presetContainer}>
          {PRESET_AMOUNTS.map(preset => (
            <TouchableOpacity
              key={preset}
              style={styles.presetButton}
              onPress={() => {
                setAmountInput(preset.toString());
                setError(null);
              }}>
              <Text style={styles.presetText}>+{preset}</Text>
            </TouchableOpacity>
          ))}
        </View>

        <Text style={styles.sectionTitle}>Metoda płatności</Text>
        <View style={styles.methodsContainer}>
          {PAYMENT_METHODS.map(method => (
            <TouchableOpacity
              key={method.id}
              style={[
                styles.methodCard,
                selectedMethod === method.id && styles.methodCardActive,
              ]}
              onPress={() => setSelectedMethod(method.id)}>
              <Text style={styles.methodIcon}>{method.icon}</Text>
              <Text
                style={[
                  styles.methodText,
                  selectedMethod === method.id && styles.methodTextActive,
                ]}>
                {method.name}
              </Text>
            </TouchableOpacity>
          ))}
        </View>

        <TouchableOpacity style={styles.submitButton} onPress={handleTopUp}>
          <Text style={styles.submitButtonText}>Sfinalizuj płatność</Text>
        </TouchableOpacity>
      </ScrollView>
      <LoadingOverlay visible={isLoading} />
    </View>
  );
};

export default WalletScreen;

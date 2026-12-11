import React, { useEffect, useState } from 'react';
import { View, Text, StyleSheet, TouchableOpacity, ScrollView, ActivityIndicator, Alert, TextInput } from 'react-native';
import {styles} from '../styles/screens/AdminDashboard.styles';
import { SafeAreaView } from 'react-native-safe-area-context';
import { useAuthStore } from '../store/useAuthStore';
import apiService from '../api/apiService';
import { TicketTypeDto } from '../types/ticket';

type TabType = 'tickets' | 'vehicles' | 'lines';

const AdminDashboard = ({ navigation }: any) => {
  const user = useAuthStore((state) => state.user);
  const signOut = useAuthStore((state) => state.signOut);
  const [activeTab, setActiveTab] = useState<TabType>('tickets');
  const [isLoading, setIsLoading] = useState(false);

  const [tickets, setTickets] = useState<TicketTypeDto[]>([]);
  const [vehicles, setVehicles] = useState<any[]>([]);
  const [lines, setLines] = useState<any[]>([]);

  const [newItemName, setNewItemName] = useState('');
  const [newItemPrice, setNewItemPrice] = useState('');
  const [newItemDuration, setNewItemDuration] = useState('');
  const [newItemZone, setNewItemZone] = useState('');

  const [editingTicketId, setEditingTicketId] = useState<number | null>(null);

  const scrollRef = React.useRef<ScrollView>(null);

  const stats = {
    totalTickets: tickets.length,
    totalVehicles: vehicles.length,
    totalLines: lines.length,
  };

  const loadAllData = async () => {
  setIsLoading(true);
  try {
    const [ticketsResponse, vehiclesResponse, linesResponse] = await Promise.all([
      apiService.getTicketTypes().catch(() => []),
      apiService.getVehicles().catch(() => []),
      apiService.getLines().catch(() => []),
    ]);

    const ticketsData = Array.isArray(ticketsResponse) ? ticketsResponse : [];

    const vehiclesData = vehiclesResponse && (vehiclesResponse as any).items 
      ? (vehiclesResponse as any).items 
      : (Array.isArray(vehiclesResponse) ? vehiclesResponse : []);

    const linesData = linesResponse && (linesResponse as any).items 
      ? (linesResponse as any).items 
      : (Array.isArray(linesResponse) ? linesResponse : []);

    setTickets(ticketsData);
    setVehicles(vehiclesData);
    setLines(linesData);
  } catch (error) {
    console.error('Błąd odświeżania danych:', error);
  } finally {
    setIsLoading(false);
  }
};

  useEffect(() => {
    loadAllData();
  }, []);

  const handleAddItem = async () => {
    if (!newItemName.trim()) return Alert.alert('Błąd', 'Wpisz nazwę');

    try {
      if (activeTab === 'tickets') {
        const ticketPayload = {
          name: newItemName,
          price: Number(newItemPrice) || 0,
          durationInMinutes: Number(newItemDuration) || 0,
          zoneLimit: Number(newItemZone) || 0,
        };
        await apiService.createTicket(ticketPayload);
      } else if (activeTab === 'vehicles') {
        await apiService.createVehicle({ vehicleId: Number(newItemName) || 0 });
      } else if (activeTab === 'lines') {
        await apiService.createLine({ name: newItemName });
      }
      
      setNewItemName('');
      setNewItemPrice('');
      setNewItemDuration('');
      setNewItemZone('');
      Alert.alert('Sukces', 'Dodano pomyślnie!');
      loadAllData();
    } catch (err) {
      Alert.alert('Błąd', 'Nie udało się dodać elementu.');
    }
  };

  const handleUpdateItem = async () => {
  if (editingTicketId === null) return;
  if (!newItemName.trim()) return Alert.alert('Błąd', 'Wpisz nazwę');

  try {
    const updatedPayload = {
      name: newItemName,
      price: Number(newItemPrice) || 0,
      durationInMinutes: Number(newItemDuration) || 0,
      zoneLimit: Number(newItemZone) || 0,
    };

    await apiService.updateTicket(editingTicketId, updatedPayload);

    setEditingTicketId(null);
    setNewItemName('');
    setNewItemPrice('');
    setNewItemDuration('');
    setNewItemZone('');
    
    Alert.alert('Sukces', 'Bilet został zaktualizowany!');
    loadAllData();
  } catch (err) {
    Alert.alert('Błąd', 'Nie udało się zaktualizować biletu.');
  }
};

const startEditTicket = (t: TicketTypeDto) => {
    setEditingTicketId(t.id);
    setNewItemName(t.name);
    setNewItemPrice(t.price ? t.price.toString() : '');
    setNewItemDuration(t.durationInMinutes ? t.durationInMinutes.toString() : '');
    setNewItemZone(t.zoneLimit ? t.zoneLimit.toString() : '');

    scrollRef.current?.scrollTo({y:0, animated: true});
  };

  const handleDeleteItem = (id: number) => {
    Alert.alert('Potwierdzenie', 'Czy na pewno chcesz to usunąć?', [
      { text: 'Anuluj' },
      {
        text: 'Usuń',
        style: 'destructive',
        onPress: async () => {
          try {
            if (activeTab === 'tickets') await apiService.deleteTicket(id);
            if (activeTab === 'vehicles') await apiService.deleteVehicle(id);
            if (activeTab === 'lines') await apiService.deleteLine(id);
            
            Alert.alert('Sukces', 'Usunięto zasób.');
            loadAllData();
          } catch (err) {
            Alert.alert('Błąd', 'Nie udało się usunąć.');
          }
        },
      },
    ]);
  };

  return (
    <SafeAreaView style={styles.container} edges={['top', 'left', 'right']}>
      <View style={styles.header}>
        <View>
          <Text style={styles.adminBadge}>PANEL ADMINISTRATORA 🛠️</Text>
          <Text style={styles.greetingText}>Cześć, {user?.name || 'Admin'}!</Text>
        </View>
        <TouchableOpacity style={styles.logoutButton} onPress={() => signOut()}>
          <Text style={styles.logoutText}>Wyloguj</Text>
        </TouchableOpacity>
      </View>

      <ScrollView ref={scrollRef} contentContainerStyle={styles.scrollContent}>
        
        <Text style={styles.sectionTitle}>Statystyki Systemu (Live)</Text>
        <View style={styles.statsGrid}>
          <View style={styles.statsCard}>
            <Text style={styles.statsValue}>{stats.totalTickets}</Text>
            <Text style={styles.statsLabel}>Typów biletów</Text>
          </View>
          <View style={styles.statsCard}>
            <Text style={styles.statsValue}>{stats.totalVehicles}</Text>
            <Text style={styles.statsLabel}>Zarejestrowanych aut</Text>
          </View>
          <View style={styles.statsCard}>
            <Text style={styles.statsValue}>{stats.totalLines}</Text>
            <Text style={styles.statsLabel}>Aktywnych linii</Text>
          </View>
        </View>

        <View style={styles.tabContainer}>
          {(['tickets', 'vehicles', 'lines'] as TabType[]).map((tab) => (
            <TouchableOpacity
              key={tab}
              style={[styles.tabButton, activeTab === tab && styles.activeTabButton]}
              onPress={() => setActiveTab(tab)}>
              <Text style={[styles.tabButtonText, activeTab === tab && styles.activeTabButtonText]}>
                {tab === 'tickets' 
                ? '🎫 Bilety' 
                : tab === 'vehicles' 
                ? '🚌 Pojazdy' 
                : '🗺️ Linie'}
              </Text>
            </TouchableOpacity>
          ))}
        </View>

        <View style={styles.formCard}>
          <Text style={styles.formTitle}>
            {activeTab === 'tickets' && '🎫 Tworzenie nowego typu biletu'}
            {activeTab === 'vehicles' && '🚌 Rejestracja nowego pojazdu'}
            {activeTab === 'lines' && '🗺️ Tworzenie nowej linii komunikacyjnej'}
          </Text>

          {activeTab === 'tickets' && (
            <>
              <TextInput
                style={styles.input}
                placeholder="Nazwa biletu (np. Jednorazowy ulgowy)"
                placeholderTextColor="#6C7A92"
                value={newItemName}
                onChangeText={setNewItemName}
              />
              <TextInput
                style={styles.input}
                placeholder="Cena (np. 4.50)"
                placeholderTextColor="#6C7A92"
                keyboardType="numeric"
                value={newItemPrice}
                onChangeText={setNewItemPrice}
              />
              <TextInput
                style={styles.input}
                placeholder="Czas ważności (w minutach)"
                placeholderTextColor="#6C7A92"
                keyboardType="numeric"
                value={newItemDuration}
                onChangeText={setNewItemDuration}
              />
              <TextInput
                style={styles.input}
                placeholder="Limit strefy (np. 1 lub 2)"
                placeholderTextColor="#6C7A92"
                keyboardType="numeric"
                value={newItemZone}
                onChangeText={setNewItemZone}
              />
            </>
          )}

          {activeTab === 'vehicles' && (
            <>
              <TextInput
                style={styles.input}
                placeholder="Numer ID pojazdu / Numer boczny (np. 104)"
                placeholderTextColor="#6C7A92"
                keyboardType="numeric"
                value={newItemName}
                onChangeText={setNewItemName}
              />
            </>
          )}

          {activeTab === 'lines' && (
            <>
              <TextInput
                style={styles.input}
                placeholder="Nazwa linii (np. Linia 15)"
                placeholderTextColor="#6C7A92"
                value={newItemName}
                onChangeText={setNewItemName}
              />
              <TextInput
                style={styles.input}
                placeholder="Przystanki początkowy i końcowy (np. Krowodrza - Podwawelskie)"
                placeholderTextColor="#6C7A92"
                value={newItemPrice} 
                onChangeText={setNewItemPrice}
              />
            </>
          )}

          <TouchableOpacity style={styles.addButton} onPress={() => handleAddItem()}>
            <Text style={styles.addButtonText}>➕ Zatwierdź i zapisz w bazie</Text>
          </TouchableOpacity>
        </View>

        {editingTicketId !== null && (
          <TouchableOpacity 
            style={[styles.addButton, { backgroundColor: '#7F8C8D', marginTop: 8 }]} 
            onPress={() => {
              setEditingTicketId(null);
              setNewItemName('');
              setNewItemPrice('');
              setNewItemDuration('');
              setNewItemZone('');
            }}
          >
    <Text style={styles.addButtonText}>❌ Anuluj edycję</Text>
  </TouchableOpacity>
)}

        <Text style={styles.sectionTitle}>Zarejestrowane zasoby</Text>
        
        {isLoading ? (
          <ActivityIndicator size="large" color="#E74C3C" />
        ) : (
          <View style={styles.listContainer}>
            {activeTab === 'tickets' && Array.isArray(tickets) && tickets.map((t, index) => (
              <View key={t.id ?? `ticket-${index}`} style={styles.listItem}>
                <View style={{ flex: 1, paddingRight: 12 }}>
                  
                  <Text style={styles.itemMainText}>
                    {t.name || `Bilet bez nazwy (#${t.id})`}
                  </Text>
                  
                  <Text style={[styles.itemSubText, { color: '#2ECC71', fontWeight: '600', marginTop: 4 }]}>
                    💰 Cena: {typeof t.price === 'number' ? t.price.toFixed(2) : '0.00'} PLN
                  </Text>
                  
                  <View style={{ flexDirection: 'row', flexWrap: 'wrap', gap: 10, marginTop: 6 }}>
                    <View style={styles.detailBadge}>
                      <Text style={styles.detailBadgeText}>
                        ⏳ Czas: {t.durationInMinutes} min
                      </Text>
                    </View>
                    
                    <View style={styles.detailBadge}>
                      <Text style={styles.detailBadgeText}>
                        🌐 Strefa: {t.zoneLimit}
                      </Text>
                    </View>

                    <View style={[styles.detailBadge, { backgroundColor: '#2C3E50' }]}>
                      <Text style={[styles.detailBadgeText, { color: '#BDC3C7' }]}>
                        🆔 ID: {t.id}
                      </Text>
                    </View>
                  </View>

                </View>
                
                <TouchableOpacity style={[styles.deleteButton, { backgroundColor: '#2980B9' }]} onPress={() => startEditTicket(t)}>
                  <Text style={styles.deleteButtonText}>Edytuj</Text>
                </TouchableOpacity>

                <TouchableOpacity style={styles.deleteButton} onPress={() => handleDeleteItem(t.id)}>
                  <Text style={styles.deleteButtonText}>Usuń</Text>
                </TouchableOpacity>
              </View>
            ))}

            {activeTab === 'vehicles' && Array.isArray(vehicles) && vehicles.map((v) => (
              <View key={v.id || v.vehicleId} style={styles.listItem}>
                <View>
                  <Text style={styles.itemMainText}>Pojazd #{v.vehicleId || v.id}</Text>
                  <Text style={styles.itemSubText}>{v.status || 'W trasie'}</Text>
                </View>
                <TouchableOpacity style={styles.deleteButton} onPress={() => handleDeleteItem(v.id || v.vehicleId)}>
                  <Text style={styles.deleteButtonText}>Usuń</Text>
                </TouchableOpacity>
              </View>
            ))}

            {activeTab === 'lines' && Array.isArray(lines) && lines.map((l) => (
              <View key={l.id} style={styles.listItem}>
                <View>
                  <Text style={styles.itemMainText}>Linia: {l.name || l.lineName}</Text>
                  <Text style={styles.itemSubText}>Liczba przystanków: {l.stops?.length || 0}</Text>
                </View>
                <TouchableOpacity style={styles.deleteButton} onPress={() => handleDeleteItem(l.id)}>
                  <Text style={styles.deleteButtonText}>Usuń</Text>
                </TouchableOpacity>
              </View>
            ))}
          </View>
        )}

      </ScrollView>
    </SafeAreaView>
  );
};

export default AdminDashboard;
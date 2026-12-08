import React, {useState} from 'react';
import {
  FlatList,
  Modal,
  Pressable,
  StyleSheet,
  Text,
  TextInput,
  View,
} from 'react-native';

import type {ConnectionStop} from '../types/connections';

type Props = {
  visible: boolean;
  title: string;
  stops: ConnectionStop[];
  selectedId?: number;
  onSelect: (stop: ConnectionStop) => void;
  onClose: () => void;
};

export default function StopPicker({
  visible,
  title,
  stops,
  selectedId,
  onSelect,
  onClose,
}: Props) {
  const [searchTerm, setSearchTerm] = useState('');

  const filteredStops = stops.filter(stop =>
    stop.name
      .toLowerCase()
      .includes(searchTerm.trim().toLowerCase()),
  );

  const close = () => {
    setSearchTerm('');
    onClose();
  };

  return (
    <Modal
      visible={visible}
      animationType="slide"
      onRequestClose={close}>

      <View style={styles.container}>

        <Text style={styles.title}>{title}</Text>

        <TextInput
          style={styles.input}
          placeholder="Wyszukaj przystanek..."
          placeholderTextColor="#64748B"
          value={searchTerm}
          onChangeText={setSearchTerm}
        />

        <FlatList
          data={filteredStops}
          keyboardShouldPersistTaps="handled"
          keyExtractor={item => String(item.id)}
          ListEmptyComponent={
            <Text style={styles.empty}>
              Nie znaleziono przystanków.
            </Text>
          }
          renderItem={({item}) => (
            <Pressable
              style={[
                styles.stop,
                selectedId === item.id &&
                  styles.selectedStop,
              ]}
              onPress={() => {
                setSearchTerm('');
                onSelect(item);
              }}>

              <Text style={styles.stopName}>
                {item.name}
              </Text>

              <Text style={styles.stopId}>
                ID: {item.id}
              </Text>

            </Pressable>
          )}
        />

        <Pressable
          style={styles.closeButton}
          onPress={close}>

          <Text style={styles.closeText}>
            Anuluj
          </Text>

        </Pressable>

      </View>
    </Modal>
  );
}

const styles = StyleSheet.create({
  container: {
    flex: 1,
    padding: 20,
    backgroundColor: '#F5F7FA',
  },
  title: {
    fontSize: 22,
    fontWeight: '700',
    color: '#172033',
    marginBottom: 16,
  },
  input: {
    backgroundColor: '#FFFFFF',
    borderWidth: 1,
    borderColor: '#CBD5E1',
    borderRadius: 12,
    padding: 14,
    color: '#172033',
    fontSize: 16,
    marginBottom: 16,
  },
  stop: {
    padding: 15,
    backgroundColor: '#FFFFFF',
    marginBottom: 8,
    borderRadius: 10,
  },
  selectedStop: {
    backgroundColor: '#DBEAFE',
  },
  stopName: {
    fontSize: 16,
    fontWeight: '500',
    color: '#172033',
  },
  stopId: {
    marginTop: 4,
    fontSize: 12,
    color: '#64748B',
  },
  closeButton: {
    padding: 15,
    backgroundColor: '#64748B',
    borderRadius: 12,
    alignItems: 'center',
    marginTop: 12,
  },
  closeText: {
    color: '#FFFFFF',
    fontWeight: '700',
  },
  empty: {
    color: '#64748B',
    textAlign: 'center',
    padding: 20,
  },
});
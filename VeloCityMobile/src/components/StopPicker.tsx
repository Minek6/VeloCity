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

import {styles} from '../styles/components/StopPicker.styles';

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
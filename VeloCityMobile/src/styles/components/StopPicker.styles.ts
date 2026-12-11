import {StyleSheet} from 'react-native';

export const styles = StyleSheet.create({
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
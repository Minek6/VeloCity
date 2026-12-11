import {StyleSheet} from 'react-native';

export const styles = StyleSheet.create({
  container: {
    position: 'absolute',
    bottom: 20,
    left: 15,
    right: 15,
    maxHeight: '50%',
    backgroundColor: '#FFFFFF',
    padding: 16,
    borderRadius: 16,
    elevation: 5,
  },

  header: {
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'space-between',
    marginBottom: 12,
  },

  headerText: {
    flex: 1,
    marginRight: 10,
  },

  stopName: {
    fontSize: 18,
    fontWeight: '700',
    color: '#346699',
  },

  subtitle: {
    fontSize: 13,
    color: '#64748B',
    marginTop: 4,
  },

  close: {
    color: '#64748B',
    fontSize: 20,
    padding: 6,
  },

  arrivalsList: {
    flexShrink: 1,
    maxHeight: 280,
  },

  arrivalRow: {
    flexDirection: 'row',
    alignItems: 'center',
    paddingVertical: 12,
    borderBottomWidth: 1,
    borderBottomColor: '#E2E8F0',
    gap: 12,
  },

  lineBox: {
    backgroundColor: '#346699',
    minWidth: 42,
    height: 40,
    paddingHorizontal: 6,
    borderRadius: 8,
    alignItems: 'center',
    justifyContent: 'center',
  },

  lineNumber: {
    color: '#FFFFFF',
    fontSize: 17,
    fontWeight: '700',
  },

  destination: {
    flex: 1,
  },

  destinationName: {
    fontSize: 14,
    fontWeight: '600',
    color: '#1E293B',
  },

  arrivalTime: {
    fontSize: 13,
    color: '#64748B',
    marginTop: 4,
  },

  terminal: {
    fontSize: 12,
    color: '#64748B',
    marginTop: 3,
  },

  minutes: {
    fontSize: 14,
    fontWeight: '700',
    color: '#334155',
  },

  arrivingSoon: {
    color: '#16A34A',
  },

  footer: {
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'space-between',
    marginTop: 14,
  },

  scheduleInfo: {
    fontSize: 11,
    color: '#94A3B8',
  },

  refresh: {
    color: '#346699',
    fontWeight: '600',
    fontSize: 13,
  },

  loader: {
    marginVertical: 20,
  },

  empty: {
    color: '#64748B',
    textAlign: 'center',
    paddingVertical: 20,
  },

  error: {
    color: '#DC2626',
    marginVertical: 10,
  },
});
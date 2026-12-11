import {StyleSheet} from 'react-native';

export const styles = StyleSheet.create({

  statusBanner: {
    backgroundColor: '#FFFFFF',
    borderRadius: 10,
    padding: 14,
    flexDirection: 'row',
    alignItems: 'center',
    marginBottom: 20,
  },

  statusDot: {
    width: 10,
    height: 10,
    borderRadius: 5,
    marginRight: 10,
  },

  statusText: {
    color: '#1A1C1E',
    fontWeight: '600',
    fontSize: 14,
  },

  header: {
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'space-between',
  },

  title: {
    fontSize: 21,
    fontWeight: '700',
    color: '#1A1C1E',
  },

  subtitle: {
    color: '#64748B',
    fontSize: 13,
    marginTop: 6,
    marginBottom: 16,
  },

  refresh: {
    color: '#346699',
    fontWeight: '600',
    paddingVertical: 8,
  },

  card: {
    backgroundColor: '#FFFFFF',
    borderRadius: 16,
    padding: 18,
    marginBottom: 16,
    borderWidth: 1,
    borderColor: '#E1E8EF',
    elevation: 2,
  },

  cardHeader: {
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'space-between',
    gap: 8,
  },

  line: {
    fontSize: 26,
    color: '#346699',
    fontWeight: '800',
  },

  status: {
    fontSize: 13,
    fontWeight: '600',
  },

  route: {
    color: '#1A1C1E',
    fontSize: 16,
    fontWeight: '600',
    marginTop: 10,
  },

  divider: {
    height: 1,
    backgroundColor: '#E2E8F0',
    marginVertical: 14,
  },

  detail: {
    color: '#64748B',
    fontSize: 14,
    marginBottom: 6,
  },

  hours: {
    color: '#1A1C1E',
    fontSize: 20,
    fontWeight: '700',
    marginTop: 6,
    marginBottom: 6,
  },

  detailsButton: {
    borderWidth: 1,
    borderColor: '#346699',
    borderRadius: 12,
    padding: 14,
    alignItems: 'center',
    marginTop: 12,
  },

  detailsButtonText: {
    color: '#346699',
    fontSize: 15,
    fontWeight: '600',
  },

  actionButton: {
    padding: 16,
    borderRadius: 12,
    alignItems: 'center',
    marginTop: 14,
  },

  startButton: {
    backgroundColor: '#16A34A',
  },

  completeButton: {
    backgroundColor: '#E74C3C',
  },

  disabledButton: {
    opacity: 0.5,
  },

  buttonText: {
    color: '#FFFFFF',
    fontSize: 16,
    fontWeight: '700',
  },

  error: {
    color: '#B91C1C',
    backgroundColor: '#FEE2E2',
    padding: 14,
    borderRadius: 10,
    marginBottom: 16,
  },

  empty: {
    textAlign: 'center',
    color: '#64748B',
    paddingVertical: 20,
  },

  loader: {
    marginVertical: 20,
  },

});
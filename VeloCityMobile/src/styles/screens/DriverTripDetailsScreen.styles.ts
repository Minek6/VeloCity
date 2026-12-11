import {StyleSheet} from 'react-native';

export const styles = StyleSheet.create({
  container: {
    flex: 1,
    backgroundColor: '#F5F7FA',
  },

  content: {
    padding: 16,
    paddingBottom: 32,
  },

  card: {
    backgroundColor: '#FFFFFF',
    borderRadius: 16,
    padding: 18,
    marginBottom: 16,
    borderWidth: 1,
    borderColor: '#E1E8EB',
    elevation: 2,
  },

  cardHeader: {
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'space-between',
    gap: 8,
  },

  line: {
    color: '#346699',
    fontSize: 28,
    fontWeight: '800',
  },

  status: {
    fontSize: 14,
    fontWeight: '600',
  },

  route: {
    fontSize: 17,
    fontWeight: '600',
    color: '#1A1C1E',
    marginTop: 8,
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

  sectionTitle: {
    fontSize: 20,
    color: '#1A1C1E',
    fontWeight: '700',
    marginBottom: 20,
  },

  mapButton: {
    borderWidth: 1,
    borderColor: '#346699',
    borderRadius: 10,
    alignItems: 'center',
    padding: 12,
    marginTop: 12,
  },

  link: {
    color: '#346699',
    fontWeight: '600',
    fontSize: 14,
  },

  stopRow: {
    flexDirection: 'row',
    minHeight: 90,
  },

  timeline: {
    width: 36,
    alignItems: 'center',
  },

  stopDot: {
    width: 28,
    height: 28,
    borderRadius: 14,
    alignItems: 'center',
    justifyContent: 'center',
  },

  stopNumber: {
    color: '#FFFFFF',
    fontSize: 12,
    fontWeight: '700',
  },

  timelineLine: {
    width: 3,
    flex: 1,
    backgroundColor: '#CBD5E1',
  },

  stopContent: {
    flex: 1,
    paddingLeft: 12,
    paddingBottom: 18,
  },

  stopName: {
    color: '#1A1C1E',
    fontSize: 16,
    fontWeight: '600',
    marginBottom: 8,
  },

  inactiveStop: {
    color: '#DC2626',
    fontSize: 12,
    marginBottom: 6,
  },

  errorCard: {
    backgroundColor: '#FEE2E2',
    borderRadius: 12,
    padding: 16,
  },

  errorText: {
    color: '#B91C1C',
    marginBottom: 12,
  },

  loader: {
    marginVertical: 24,
  },
  
  actualTime: {
    fontSize: 13,
    fontWeight: '600',
    marginTop: 6,
  },

  servedText: {
    color: '#16A34A',
    fontSize: 12,
    fontWeight: '600',
    marginTop: 8,
  },

  nextStopContainer: {
    backgroundColor: '#EFF6FF',
    padding: 12,
    borderRadius: 10,
    marginTop: 12,
  },

  nextStopText: {
    color: '#346699',
    fontSize: 13,
    fontWeight: '600',
    marginBottom: 8,
  },

  recordButton: {
    backgroundColor: '#346699',
    padding: 14,
    borderRadius: 10,
    alignItems: 'center',
  },

  recordButtonText: {
    color: '#FFFFFF',
    fontSize: 14,
    fontWeight: '700',
  },

  completeButton: {
    backgroundColor: '#16A34A',
    padding: 16,
    borderRadius: 12,
    alignItems: 'center',
    marginTop: 20,
  },

  bottomPanel: {
    backgroundColor: '#FFFFFF',
    borderTopWidth: 1,
    borderTopColor: '#E2E8F0',
    padding: 16,
    elevation: 8,
  },

  bottomLabel: {
    fontSize: 11,
    fontWeight: '700',
    color: '#64748B',
    letterSpacing: 0.8,
    marginBottom: 6,
  },

  bottomStopName: {
    fontSize: 21,
    fontWeight: '700',
    color: '#1A1C1E',
    marginBottom: 6,
  },

  bottomTime: {
    fontSize: 14,
    color: '#64748B',
    marginBottom: 12,
  },
});
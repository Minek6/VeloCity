import {StyleSheet} from 'react-native';

export const styles = StyleSheet.create({
  container: {
    flex: 1,
    backgroundColor: '#F5F7FA',
  },
  content: {
    padding: 16,
    paddingBottom: 24,
  },
  summary: {
    marginBottom: 12,
  },
  line: {
    fontSize: 26,
    fontWeight: '700',
    color: '#346699',
  },
  routeName: {
    fontSize: 16,
    color: '#334155',
    marginTop: 4,
  },
  date: {
    fontSize: 12,
    color: '#64748B',
    marginTop: 4,
  },
  hours: {
    fontSize: 28,
    fontWeight: '700',
    color: '#172033',
    marginTop: 16,
  },
  journey: {
    fontSize: 15,
    color: '#334155',
    marginVertical: 8,
  },
  sectionTitle: {
    fontSize: 18,
    fontWeight: '700',
    color: '#172033',
    marginTop: 20,
  },
  stopRow: {
    flexDirection: 'row',
    alignItems: 'center',
    backgroundColor: '#FFFFFF',
    minHeight: 64,
    paddingRight: 16,
  },
  timeline: {
    width: 36,
    alignSelf: 'stretch',
    alignItems: 'center',
    justifyContent: 'center',
  },
  dot: {
    width: 12,
    height: 12,
    borderRadius: 6,
    backgroundColor: '#FFFFFF',
    borderWidth: 2,
    borderColor: '#94A3B8',
    zIndex: 1,
  },
  selectedDot: {
    borderColor: '#346699',
    backgroundColor: '#346699',
  },
  topLine: {
    position: 'absolute',
    top: 0,
    bottom: '50%',
    width: 2,
    backgroundColor: '#CBD5E1',
  },
  bottomLine: {
    position: 'absolute',
    top: '50%',
    bottom: 0,
    width: 2,
    backgroundColor: '#CBD5E1',
  },
  selectedLine: {
    backgroundColor: '#346699',
  },
  stopContent: {
    flex: 1,
    paddingVertical: 12,
    paddingRight: 8,
  },
  stopName: {
    fontSize: 14,
    color: '#334155',
  },
  selectedStopName: {
    color: '#346699',
    fontWeight: '700',
  },
  stopLabel: {
    fontSize: 12,
    color: '#346699',
    marginTop: 4,
  },
  timeColumn: {
    alignItems: 'flex-end',
  },
  stopTime: {
    fontSize: 15,
    fontWeight: '600',
    color: '#172033',
  },
  secondaryButton: {
    borderWidth: 1,
    borderColor: '#346699',
    backgroundColor: '#FFFFFF',
    borderRadius: 12,
    padding: 14,
    marginTop: 16,
    alignItems: 'center',
  },
  link: {
    color: '#346699',
    fontWeight: '600',
  },
  footer: {
    backgroundColor: '#FFFFFF',
    padding: 16,
    borderTopWidth: 1,
    borderTopColor: '#E2E8F0',
  },
  purchaseButton: {
    backgroundColor: '#346699',
    padding: 16,
    alignItems: 'center',
    borderRadius: 12,
  },
  purchaseText: {
    fontSize: 16,
    color: '#FFFFFF',
    fontWeight: '700',
  },
  disabledButton: {
    opacity: 0.5,
  },
  warning: {
    fontSize: 12,
    color: '#B45309',
    marginVertical: 8,
  },
  loader: {
    marginTop: 40,
  },
  errorContainer: {
    padding: 20,
  },
  error: {
    color: '#DC2626',
  },
  plannedTime: {
    fontSize: 12,
    color: '#64748B',
    textDecorationLine: 'line-through',
  },

  delayText: {
    fontSize: 12,
    fontWeight: '600',
    marginTop: 2,
  },

  delayOnTime: {
    color: '#15803D',
  },

  delayLate: {
    color: '#B45309',
  },

  delayEarly: {
    color: '#DC2626',
  },

  delayUnknown: {
    color: '#64748B',
  },
  liveStatus: {
    backgroundColor: '#EFF6FF',
    borderRadius: 12,
    padding: 12,
    marginTop: 12,
  },

  liveStatusTitle: {
    fontSize: 14,
    fontWeight: '700',
    color: '#346699',
  },

  eventTime: {
    alignItems: 'flex-end',
    marginVertical: 5,
  },

  eventLabel: {
    fontSize: 11,
    color: '#64748B',
  },

  estimatedTime: {
    color: '#346699',
  },

  forecastLabel: {
    fontSize: 11,
    color: '#346699',
  },

  servedDot: {
    backgroundColor: '#16A34A',
    borderColor: '#16A34A',
  },

  currentStopDot: {
    width: 16,
    height: 16,
    borderRadius: 8,
    backgroundColor: '#346699',
    borderColor: '#BFDBFE',
    borderWidth: 3,
  },

  servedLabel: {
    fontSize: 12,
    color: '#15803D',
    marginTop: 3,
  },

  currentStopLabel: {
    fontSize: 12,
    fontWeight: '600',
    color: '#346699',
    marginTop: 3,
  },

  journeyForecast: {
    fontSize: 18,
    fontWeight: '700',
    color: '#346699',
    marginTop: 8,
  },
});
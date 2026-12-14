import {StyleSheet} from 'react-native';

export const styles = StyleSheet.create({
  container: {
    flex: 1,
    backgroundColor: '#F5F7FA',
  },
  content: {
    padding: 16,
    paddingBottom: 30,
  },
  title: {
    fontSize: 24,
    fontWeight: '700',
    color: '#172033',
  },
  subtitle: {
    color: '#64748B',
    marginTop: 4,
    marginBottom: 20,
  },
  label: {
    fontSize: 14,
    fontWeight: '600',
    color: '#334155',
    marginBottom: 6,
  },
  stopButton: {
    backgroundColor: '#FFFFFF',
    padding: 16,
    borderRadius: 12,
    borderWidth: 1,
    borderColor: '#CBD5E1',
    marginBottom: 12,
  },
  stopText: {
    fontSize: 16,
    color: '#172033',
    fontWeight: '500',
  },
  swapButton: {
    alignSelf: 'center',
    marginBottom: 14,
  },
  link: {
    color: '#1769E0',
    fontWeight: '600',
  },
  dateTimeRow: {
    flexDirection: 'row',
    gap: 12,
    marginTop: 8,
  },
  dateField: {
    flex: 2,
  },
  timeField: {
    flex: 1,
  },
  input: {
    backgroundColor: '#FFFFFF',
    borderWidth: 1,
    borderColor: '#CBD5E1',
    borderRadius: 12,
    padding: 13,
    fontSize: 16,
    color: '#172033',
  },
  secondaryButton: {
    padding: 14,
    alignItems: 'center',
  },
  searchButton: {
    backgroundColor: '#1769E0',
    padding: 16,
    borderRadius: 12,
    alignItems: 'center',
    marginVertical: 12,
  },
  disabledButton: {
    opacity: 0.5,
  },
  searchText: {
    color: '#FFFFFF',
    fontWeight: '700',
    fontSize: 16,
  },
  resultsTitle: {
    fontSize: 17,
    fontWeight: '700',
    color: '#172033',
    marginVertical: 12,
  },
  card: {
    backgroundColor: '#FFFFFF',
    borderRadius: 12,
    padding: 16,
    marginBottom: 12,
    borderWidth: 1,
    borderColor: '#E2E8F0',
  },
  cardHeader: {
    flexDirection: 'row',
    justifyContent: 'space-between',
  },
  line: {
    fontWeight: '700',
    color: '#1769E0',
    fontSize: 16,
  },
  duration: {
    color: '#64748B',
  },
  hours: {
    fontSize: 24,
    fontWeight: '700',
    color: '#172033',
    marginVertical: 10,
  },
  route: {
    color: '#334155',
    fontSize: 14,
  },
  routeName: {
    color: '#64748B',
    marginTop: 6,
    fontSize: 12,
  },
  direct: {
    color: '#15803D',
    marginTop: 10,
    fontWeight: '500',
  },
  select: {
    color: '#1769E0',
    fontWeight: '700',
    marginTop: 12,
  },
  empty: {
    color: '#64748B',
    textAlign: 'center',
    marginTop: 16,
  },
  error: {
    color: '#DC2626',
    marginVertical: 10,
  },
  departurePending: {
    fontSize: 12,
    fontWeight: '600',
    color: '#B45309',
    marginTop: 4,
  },
});
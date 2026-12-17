import {StyleSheet} from 'react-native';

export const styles = StyleSheet.create({
  container: {
    flex: 1,
    backgroundColor: '#F5F7FA',
  },
  header: {
    padding: 16,
    paddingBottom: 8,
  },
  title: {
    fontSize: 24,
    fontWeight: '700',
    color: '#1A1C1E',
  },
  subtitle: {
    fontSize: 14,
    color: '#64748B',
    marginTop: 6,
    marginBottom: 16,
  },
  filters: {
    flexDirection: 'row',
    flexWrap: 'wrap',
    gap: 8,
  },
  filterButton: {
    backgroundColor: '#FFFFFF',
    borderWidth: 1,
    borderColor: '#DCE3EB',
    paddingHorizontal: 12,
    paddingVertical: 10,
    borderRadius: 10,
  },
  selectedFilter: {
    backgroundColor: '#346699',
    borderColor: '#346699',
  },
  filterText: {
    fontSize: 13,
    fontWeight: '600',
    color: '#334155',
  },
  selectedFilterText: {
    color: '#FFFFFF',
  },
  listContent: {
    padding: 16,
    paddingBottom: 30,
  },
  card: {
    backgroundColor: '#FFFFFF',
    borderRadius: 14,
    padding: 16,
    marginBottom: 12,
    borderWidth: 1,
    borderColor: '#E1E8EF',
    elevation: 2,
  },
  cardHeader: {
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'space-between',
    gap: 12,
  },
  ticketName: {
    flex: 1,
    fontSize: 17,
    fontWeight: '700',
    color: '#1A1C1E',
  },
  price: {
    fontSize: 17,
    fontWeight: '700',
    color: '#346699',
  },
  status: {
    fontSize: 14,
    fontWeight: '600',
    marginTop: 8,
    marginBottom: 12,
  },
  separator: {
    height: 1,
    backgroundColor: '#E2E8F0',
    marginVertical: 12,
  },
  detail: {
    fontSize: 13,
    color: '#64748B',
    marginBottom: 6,
  },
  emptyText: {
    textAlign: 'center',
    color: '#64748B',
    marginTop: 30,
  },
  loader: {
    marginVertical: 20,
  },
  loadMoreButton: {
    backgroundColor: '#FFFFFF',
    borderWidth: 1,
    borderColor: '#346699',
    padding: 14,
    borderRadius: 12,
    alignItems: 'center',
  },
  loadMoreText: {
    color: '#346699',
    fontWeight: '600',
  },
  errorContainer: {
    backgroundColor: '#FEE2E2',
    marginHorizontal: 16,
    padding: 12,
    borderRadius: 10,
  },
  errorText: {
    color: '#B91C1C',
  },
  retryText: {
    color: '#346699',
    fontWeight: '600',
    marginTop: 10,
  },
  refundContainer: {
    backgroundColor: '#DCFCE7',
    borderRadius: 10,
    padding: 12,
    marginTop: 8,
  },

  refundTitle: {
    color: '#166534',
    fontSize: 14,
    fontWeight: '600',
  },

  refundAmount: {
    color: '#15803D',
    fontSize: 22,
    fontWeight: '700',
    marginVertical: 6,
  },

  cancelledContainer: {
    backgroundColor: '#FEF2F2',
    borderWidth: 1,
    borderColor: '#FECACA',
    borderRadius: 12,
    padding: 14,
    marginTop: 12,
    marginBottom: 8,
  },

  cancelledText: {
    fontSize: 14,
    color: '#991B1B',
    lineHeight: 20,
  },
  
  cancelledTitle: {
    fontSize: 15,
    fontWeight: '700',
    color: '#B91C1C',
    marginBottom: 8,
  },

  cancelledReasonLabel: {
    fontSize: 13,
    fontWeight: '600',
    color: '#991B1B',
    marginBottom: 4,
  },
});
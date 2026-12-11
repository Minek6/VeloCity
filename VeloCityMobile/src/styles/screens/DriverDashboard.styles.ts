import {StyleSheet} from 'react-native';

export const styles = StyleSheet.create({
  container: { 
    flex: 1, 
    backgroundColor: '#F5F7FA' 
  },
  padding: { 
    padding: 20 
  },
  header: { 
    marginBottom: 16, 
    marginTop: 10 
  },
  roleBadge: { 
    color: '#E67E22', 
    fontWeight: 'bold', 
    fontSize: 12, 
    letterSpacing: 1 
  },
  welcomeText: { 
    fontSize: 26, 
    fontWeight: 'bold', 
    color: '#1A1C1E',
    marginTop: 4
  },
  statusBanner: {
    backgroundColor: '#FFF',
    borderRadius: 10,
    padding: 12,
    flexDirection: 'row',
    alignItems: 'center',
    marginBottom: 20,
    borderWidth: 1,
    borderColor: '#E0E0E0',
  },
  statusDot: {
    width: 10,
    height: 10,
    borderRadius: 5,
    marginRight: 10,
  },
  statusText: {
    fontSize: 13,
    fontWeight: 'bold',
    color: '#1A1C1E',
  },
  routeCard: {
    backgroundColor: '#FFF',
    borderRadius: 16,
    padding: 20,
    elevation: 3,
    shadowColor: '#000',
    shadowOffset: { width: 0, height: 2 },
    shadowOpacity: 0.05,
    shadowRadius: 6,
    marginBottom: 24,
  },
  cardLabel: {
    fontSize: 11,
    color: '#8E9297',
    fontWeight: 'bold',
    letterSpacing: 0.5,
  },
  lineText: {
    fontSize: 32,
    fontWeight: '900',
    color: '#346699',
    marginTop: 4,
  },
  routeRow: {
    flexDirection: 'row',
    alignItems: 'center',
    marginTop: 10,
    marginBottom: 16,
  },
  stationText: {
    fontSize: 16,
    fontWeight: '600',
    color: '#1A1C1E',
  },
  arrowText: {
    marginHorizontal: 10,
    color: '#8E9297',
    fontSize: 16,
  },
  divider: {
    height: 1,
    backgroundColor: '#EEF0F2',
    marginBottom: 16,
  },
  infoRow: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    marginBottom: 8,
  },
  infoLabel: {
    color: '#666',
    fontSize: 14,
  },
  infoValue: {
    fontWeight: '600',
    color: '#1A1C1E',
    fontSize: 14,
  },
  actionButton: {
    width: '100%',
    padding: 18,
    borderRadius: 14,
    alignItems: 'center',
    justifyContent: 'center',
    elevation: 2,
    shadowColor: '#000',
    shadowOffset: { width: 0, height: 2 },
    shadowOpacity: 0.1,
    shadowRadius: 4,
    marginBottom: 24,
  },
  buttonStart: {
    backgroundColor: '#2ECC71',
  },
  buttonStop: {
    backgroundColor: '#E74C3C',
  },
  buttonText: {
    color: '#FFF',
    fontSize: 18,
    fontWeight: 'bold',
  },
  shiftSummary: {
    backgroundColor: '#EAEDF1',
    borderRadius: 12,
    padding: 16,
  },
  summaryTitle: {
    fontSize: 14,
    fontWeight: 'bold',
    color: '#1A1C1E',
    marginBottom: 12,
  },
  summaryRow: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    marginBottom: 6,
  },
  summaryLabel: {
    fontSize: 13,
    color: '#555',
  },
  summaryValue: {
    fontSize: 13,
    fontWeight: 'bold',
    color: '#1A1C1E',
  },
  ticketVerificationCard: {
    backgroundColor: '#FFF',
    borderRadius: 16,
    padding: 20,
    marginBottom: 24,
    elevation: 3,
  },
  verificationTitle: {
    fontSize: 20,
    fontWeight: 'bold',
    color: '#1A1C1E',
    marginTop: 8,
    marginBottom: 8,
  },
  verificationDescription: {
    fontSize: 14,
    color: '#666',
    lineHeight: 21,
    marginBottom: 16,
  },
  verifyButton: {
    backgroundColor: '#346699',
    padding: 16,
    borderRadius: 12,
    alignItems: 'center',
  },
  scannerContainer: {
  backgroundColor: '#FFF',
  borderRadius: 16,
  padding: 16,
  marginBottom: 24,
  },
  cameraPreview: {
    width: '100%',
    height: '100%',
  },
  closeScannerButton: {
    backgroundColor: '#E74C3C',
    padding: 16,
    borderRadius: 12,
    alignItems: 'center',
    marginTop: 16,
  },
  modalOverlay: {
    flex: 1,
    backgroundColor: 'rgba(0, 0, 0, 0.65)',
    justifyContent: 'center',
    padding: 20,
  },

  scannerModal: {
    backgroundColor: '#FFFFFF',
    borderRadius: 20,
    padding: 20,
    width: '100%',
    maxWidth: 450,
    alignSelf: 'center',
  },

  modalHeader: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    alignItems: 'center',
    marginBottom: 16,
  },

  modalTitle: {
    fontSize: 20,
    fontWeight: '700',
    color: '#1A1C1E',
  },

  modalClose: {
    fontSize: 24,
    color: '#64748B',
    padding: 4,
  },

  scannerDescription: {
    fontSize: 14,
    color: '#64748B',
    textAlign: 'center',
    marginBottom: 16,
  },

  cameraContainer: {
    height: 300,
    borderRadius: 12,
    overflow: 'hidden',
    justifyContent: 'center',
    alignItems: 'center',
    backgroundColor: '#000000',
  },

  scanFrame: {
    position: 'absolute',
    width: '65%',
    aspectRatio: 1,
    borderWidth: 3,
    borderColor: '#FFFFFF',
    borderRadius: 16,
  },

  verificationLoading: {
    paddingVertical: 40,
    gap: 20,
    alignItems: 'center',
  },

  resultContainer: {
    padding: 20,
    borderRadius: 12,
    marginBottom: 16,
    alignItems: 'center',
  },

  resultIcon: {
    fontSize: 48,
    fontWeight: '700',
  },

  resultTitle: {
    fontSize: 22,
    fontWeight: '700',
    color: '#1A1C1E',
    marginVertical: 12,
  },

  resultMessage: {
    fontSize: 14,
    color: '#334155',
    textAlign: 'center',
    lineHeight: 22,
  },
});
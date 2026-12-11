import {StyleSheet} from 'react-native';

export const styles = StyleSheet.create({
  container: { 
    flex: 1, 
    backgroundColor: '#111318' 
},
  scrollContent: { 
    paddingHorizontal: 20, 
    paddingBottom: 40 
},
  sectionTitle: { 
    fontSize: 14, 
    fontWeight: 'bold', 
    color: '#8A94A6', 
    marginTop: 26, 
    marginBottom: 12, 
    textTransform: 'uppercase', 
    letterSpacing: 0.5 
},
  header: { 
    flexDirection: 'row', 
    justifyContent: 'space-between', 
    alignItems: 'center', 
    paddingHorizontal: 20, 
    paddingVertical: 20, 
    borderBottomWidth: 1, 
    borderColor: '#1F242F' 
},
  adminBadge: { 
    fontSize: 10, 
    fontWeight: 'bold', 
    color: '#E74C3C', 
    letterSpacing: 1 
},
  greetingText: { 
    fontSize: 22, 
    fontWeight: 'bold', 
    color: '#FFFFFF', 
    marginTop: 4 
},
  logoutButton: { 
    backgroundColor: '#1F242F', 
    paddingVertical: 8, 
    paddingHorizontal: 14, 
    borderRadius: 8, 
    borderWidth: 1, 
    borderColor: '#252B36' 
},
  logoutText: { 
    color: '#BDC3C7', 
    fontSize: 12, 
    fontWeight: '600' 
},
  statsGrid: { 
    flexDirection: 'row', 
    justifyContent: 'space-between', 
    marginBottom: 10 
},
  statsCard: { 
    backgroundColor: '#1C1F26', 
    width: '31%', borderRadius: 12, 
    padding: 14, alignItems: 'center', 
    borderWidth: 1, borderColor: '#252B36', 
    elevation: 2, shadowColor: '#000', 
    shadowOffset: { 
        width: 0, 
        height: 2 
    }, 
    shadowOpacity: 0.2, shadowRadius: 3 
},
  statsValue: { 
    fontSize: 20, 
    fontWeight: 'bold', 
    color: '#FFFFFF' 
},
  statsLabel: { 
    fontSize: 10, 
    color: '#6C7A92', 
    marginTop: 6, 
    textAlign: 'center', 
    fontWeight: '500' 
},
  tabContainer: { 
    flexDirection: 'row', 
    backgroundColor: '#1C1F26', 
    borderRadius: 12, 
    padding: 4, 
    marginTop: 15, 
    borderWidth: 1, 
    borderColor: '#252B36' 
},
  tabButton: { 
    flex: 1, 
    paddingVertical: 12, 
    alignItems: 'center', 
    borderRadius: 9 
},
  activeTabButton: { 
    backgroundColor: '#E74C3C' 
},
  tabButtonText: { 
    color: '#6C7A92', 
    fontWeight: 'bold', 
    fontSize: 13 
},
  activeTabButtonText: { 
    color: '#FFFFFF' 
},
  formCard: { 
    backgroundColor: '#1C1F26', 
    borderRadius: 14, 
    padding: 18, 
    marginTop: 18, 
    borderWidth: 1, 
    borderColor: '#252B36' 
},
  formTitle: { 
    color: '#FFFFFF', 
    fontSize: 14, 
    fontWeight: 'bold', 
    marginBottom: 14 
},
  input: { 
    backgroundColor: '#111318', 
    color: '#FFFFFF', 
    padding: 14, 
    borderRadius: 8, 
    marginBottom: 12, 
    borderWidth: 1, 
    borderColor: '#252B36', 
    fontSize: 14 
},
  addButton: { 
    backgroundColor: '#2E7D32', 
    padding: 14, 
    borderRadius: 8, 
    alignItems: 'center', 
    marginTop: 4 
},
  addButtonText: { 
    color: '#FFFFFF', 
    fontWeight: 'bold', 
    fontSize: 15 
},
  detailBadge: { 
    backgroundColor: '#1F242F', 
    paddingVertical: 4, 
    paddingHorizontal: 8, 
    borderRadius: 6, 
    borderWidth: 1, 
    borderColor: '#252B36' 
},
  detailBadgeText: { 
    color: '#8A94A6', 
    fontSize: 11, 
    fontWeight: '500' 
},
  listContainer: { 
    gap: 10 
},
  listItem: { 
    flexDirection: 'row', 
    justifyContent: 'space-between', 
    alignItems: 'center', 
    backgroundColor: '#1C1F26', 
    padding: 16, 
    borderRadius: 12, 
    borderWidth: 1, 
    borderColor: '#252B36' 
},
  itemMainText: { 
    color: '#FFFFFF', 
    fontSize: 15, 
    fontWeight: 'bold' 
},
  itemSubText: { 
    color: '#6C7A92', 
    fontSize: 12, 
    marginTop: 4 
},
  deleteButton: { 
    backgroundColor: '#C0392B', 
    paddingVertical: 8, 
    paddingHorizontal: 14, 
    borderRadius: 7 
},
  deleteButtonText: { 
    color: '#FFFFFF', 
    fontSize: 12, 
    fontWeight: 'bold' 
},
});
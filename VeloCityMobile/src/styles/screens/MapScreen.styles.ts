import {StyleSheet} from 'react-native';

export const styles = StyleSheet.create({
  container: {
    flex: 1,
  },
  map: {
    flex: 1,
  },
  message: {
    position: 'absolute',
    top: 20,
    alignSelf: 'center',
    backgroundColor: 'white',
    padding: 12,
    borderRadius: 8,
    elevation: 3,
  },
  stopInfo: {
    position: 'absolute',
    bottom: 20,
    left: 15,
    right: 15,
    backgroundColor: 'white',
    padding: 16,
    borderRadius: 12,
    elevation: 5,
  },
  stopName: {
    fontSize: 18,
    fontWeight: 'bold',
    marginBottom: 8,
    color: '#346699',
  },
  closeButton: {
    marginTop: 12,
    color: '#346699',
    fontWeight: 'bold',
  },
});
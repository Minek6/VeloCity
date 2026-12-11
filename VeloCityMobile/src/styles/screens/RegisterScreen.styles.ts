import {StyleSheet} from 'react-native';

export const styles = StyleSheet.create({

  content: {
    flex: 1,
    padding: 24,
    justifyContent: 'center',
    backgroundColor: '#F5F7FA',
  },

  logoContainer: {
    alignItems: 'center',
    marginBottom: 48,
  },

  logo: {
    width: 150,
    height: 100,
  },

  brandName: {
    fontSize: 36,
    fontWeight: '900',
    color: '#346699',
    letterSpacing: 1,
  },

  subtitle: {
    fontSize: 14,
    color: '#666',
    marginTop: 4,
  },

  form: {
    gap: 16,
  },

  input: {
    backgroundColor: '#FFF',
    padding: 16,
    borderRadius: 12,
    color: '#666',
    borderWidth: 1,
    borderColor: '#E1E8EF',
    fontSize: 16,
  },

  button: {
    backgroundColor: '#346699',
    padding: 18,
    borderRadius: 12,
    alignItems: 'center',
    marginTop: 8,
    elevation: 3,
  },

  buttonText: {
    color: '#FFF',
    fontSize: 18,
    fontWeight: 'bold',
  },

  inputError: {
    borderColor: '#FF3B30',
  },

  errorText: {
    color: '#FF3B30',
    fontSize: 12,
    marginTop: -8,
    marginLeft: 4,
  },

  globalErrorContainer: {
    backgroundColor: '#FFE5E5',
    padding: 12,
    borderRadius: 8,
    borderLeftWidth: 4,
    borderLeftColor: '#FF3B30',
    marginBottom: 4,
  },

  globalErrorText: {
    color: '#D92D20',
    fontSize: 14,
    fontWeight: '500',
    textAlign: 'center',
  },

  footerText: {
    textAlign: 'center',
    color: '#346699',
    marginTop: 24,
    fontWeight: '600',
  },
});
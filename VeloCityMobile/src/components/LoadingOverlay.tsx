import React from 'react';
import { View, StyleSheet, Modal } from 'react-native';
import LottieView from 'lottie-react-native';
import {styles} from '../styles/components/LoadingOverlay.styles';

interface Props {
  visible: boolean;
}

const LoadingOverlay = ({ visible }: Props) => {
  return (
    <Modal transparent={true} animationType="fade" visible={visible}>
      <View style={styles.overlay}>
          <LottieView
            source={require('../assets/animations/loading-velo.json')}
            style={styles.animation}
            autoPlay
            loop
            resizeMode="contain"
          />
        </View>
    </Modal>
  );
};

export default LoadingOverlay;

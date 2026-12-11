import React, { useState } from 'react';
import { NavigationContainer } from '@react-navigation/native';
import { createNativeStackNavigator } from '@react-navigation/native-stack';

import { RootStackParamList } from './types';
import LoginScreen from '../screens/LoginScreen';
import RegisterScreen from '../screens/RegisterScreen';
import PurchaseTicketScreen from '../screens/PurchaseTicketScreen';
import { useAuthStore } from '../store/useAuthStore';
import MainTabNavigator from './MainTabNavigator';
import TicketHistoryScreen from '../screens/TicketHistoryScreen';
import ConnectionDetailsScreen from '../screens/ConnectionDetailsScreen';
import DriverTripDetailsScreen from '../screens/DriverTripDetailsScreen';

const Stack = createNativeStackNavigator<RootStackParamList>();

function RootNavigator(): React.JSX.Element {
  const isLoggedIn = useAuthStore((state) => state.isLoggedIn);
  const role = useAuthStore(state => state.user?.role,);
  const canAccessMobile =
    isLoggedIn &&
    (
      role === 'Passenger' ||
      role === 'Driver'
    );
  return (
    
    <NavigationContainer>
      <Stack.Navigator screenOptions={{ headerShown: false }}>
        {canAccessMobile ? (
          <>
            <Stack.Screen name="Main" component={MainTabNavigator} />
            {role === 'Passenger' && (
              <>
                <Stack.Screen
                  name="PurchaseTicket"
                  component={PurchaseTicketScreen}
                />

                <Stack.Screen
                  name="TicketHistory"
                  component={TicketHistoryScreen}
                />
              </>
            )}
            <Stack.Screen name="ConnectionDetails" component={ConnectionDetailsScreen} />
            {role === 'Driver' && (
              <Stack.Screen
                name="DriverTripDetails"
                component={DriverTripDetailsScreen}
                options={{
                  headerShown: true,
                  title: 'Szczegóły realizacji',
                  headerTintColor: '#346699',
                }}
              />
            )}
          </>
         ) : (
          <>
            <Stack.Screen name="Login" component={LoginScreen} />
            <Stack.Screen name="Register" component={RegisterScreen} />
          </>
         )}
      </Stack.Navigator>
    </NavigationContainer>
  );
}

export default RootNavigator;

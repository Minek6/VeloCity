import React from 'react';

import {
  createBottomTabNavigator,
} from '@react-navigation/bottom-tabs';

import Icon, {
  IoniconsIconName,
} from '@react-native-vector-icons/ionicons';

import {useNavigation} from '@react-navigation/native';

import type {
  NativeStackNavigationProp,
} from '@react-navigation/native-stack';

import type {
  RootStackParamList,
} from './types';

import {useAuthStore} from '../store/useAuthStore';

import DashboardScreen from '../screens/DashboardScreen';

import WalletTabNavigator from './WalletTabNavigator';

import ProfileScreen from '../screens/ProfileScreen';

import MapScreen from '../screens/MapScreen';

import ConnectionSearchScreen
  from '../screens/ConnectionSearchScreen';

const Tab = createBottomTabNavigator();

type RootNavigation =
  NativeStackNavigationProp<RootStackParamList>;

function ConnectionSearchTab(): React.JSX.Element {
  const navigation = useNavigation<RootNavigation>();

  return (
    <ConnectionSearchScreen
      onSelectConnection={connection => {
        navigation.navigate('ConnectionDetails', {
          scheduledTripId: connection.scheduledTripId,
          serviceDate: connection.serviceDate,
          connection,
        });
      }}
    />
  );
}

const MainTabNavigator = () => {

  const role = useAuthStore(
    state => state.user?.role,
  );

  const isPassenger = role === 'Passenger';

  return (
    <Tab.Navigator
      key={role}
      screenOptions={({route}) => ({
        headerShown: false,

        tabBarActiveTintColor: '#346699',

        tabBarInactiveTintColor: 'gray',

        tabBarIcon: ({color, size}) => {

          let iconName: IoniconsIconName =
            'home-outline';

          switch (route.name) {
            case 'Dashboard':
              iconName = 'home-outline';
              break;

            case 'Routes':
              iconName = 'git-branch-outline';
              break;

            case 'Map':
              iconName = 'map-outline';
              break;

            case 'PaymentHistory':
              iconName = 'wallet-outline';
              break;

            case 'Profile':
              iconName = 'person-outline';
              break;
          }

          return (
            <Icon
              name={iconName}
              size={size}
              color={color}
            />
          );
        },
      })}>

      <Tab.Screen
        name="Dashboard"
        component={DashboardScreen}
        options={{title: 'Pulpit'}}
      />

      {isPassenger && (
        <Tab.Screen
          name="Routes"
          component={ConnectionSearchTab}
          options={{title: 'Połączenia'}}
        />
      )}

      <Tab.Screen
        name="Map"
        component={MapScreen}
        options={{title: 'Mapa'}}
      />

      {isPassenger && (
        <Tab.Screen
          name="PaymentHistory"
          component={WalletTabNavigator}
          options={{title: 'Portfel'}}
        />
      )}

      <Tab.Screen
        name="Profile"
        component={ProfileScreen}
        options={{title: 'Profil'}}
      />

    </Tab.Navigator>
  );
};

export default MainTabNavigator;
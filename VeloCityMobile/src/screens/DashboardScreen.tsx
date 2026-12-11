import React from 'react';

import {useAuthStore} from '../store/useAuthStore';

import PassengerDashboard from './PassengerDashboard';

import DriverDashboard from './DriverDashboard';

import AdminDashboard from './AdminDashboard';

export default function DashboardScreen({
  navigation,
}: any) {

  const {isLoggedIn, user} = useAuthStore();

  if (!isLoggedIn || !user) {
    return null;
  }

  switch (user.role) {

    case 'Admin':
      return (
        <AdminDashboard navigation={navigation} />
      );

    case 'Driver':
      return (
        <DriverDashboard navigation={navigation} />
      );

    case 'Passenger':
      return (
        <PassengerDashboard navigation={navigation} />
      );

    default:
      return null;
  }
}
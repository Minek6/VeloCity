import type {SelectedConnection} from '../types/connections';

export type {SelectedConnection} from '../types/connections';

export type RootStackParamList = {
  Login: undefined;
  Register: undefined;
  Main: {
    screen?: string;
    params?: {
      screen: string;
    };
  };
  PurchaseTicket: {
    connection?: SelectedConnection;
  } | undefined;
  TicketHistory: undefined;

  ConnectionDetails: {
    scheduledTripId: number;
    serviceDate: string;
    connection?: SelectedConnection;
    selectedRouteStopId?: number;
  };
  DriverTripDetails: {
    tripId: number;
  };
};

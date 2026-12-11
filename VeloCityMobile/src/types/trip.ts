import type {RouteGeometryDto} from './connections';

export type TripStatus =
  | 'Scheduled'
  | 'InProgress'
  | 'Completed'
  | 'Cancelled';

export interface TripDto {
  id: number;
  scheduledTripId: number | null;

  lineId: number;
  lineName: string;

  routeId: number | null;
  routeName: string | null;

  vehicleId: number;
  vehicleSideNumber: string;

  driverId: number;
  driverName: string;

  date: string;
  status: TripStatus;
  isActive: boolean;

  plannedDepartureTime: string | null;
  plannedArrivalTime: string | null;

  actualStartAt: string | null;
  actualEndAt: string | null;
}

export interface DriverTripStopDto {
  routeStopId: number;
  stopId: number;
  stopName: string;
  sequence: number;

  latitude: number;
  longitude: number;

  isActive: boolean;

  arrivalAt: string;
  departureAt: string;

  actualArrivalAt: string | null;
  actualDepartureAt: string | null;

  arrivalDelayMinutes: number | null;
  departureDelayMinutes: number | null;
}

export interface DriverTripNextActionDto {
  routeStopId: number;
  action: 'Arrival' | 'Departure';
}

export interface DriverTripDetailsDto {
  trip: TripDto;
  stops: DriverTripStopDto[];
  geometry: RouteGeometryDto | null;

  nextAction: DriverTripNextActionDto | null;
  canComplete: boolean;
}
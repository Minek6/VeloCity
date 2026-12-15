export type ConnectionStop = {
  id: number;
  name: string;
};

export type SelectedConnection = {
  scheduledTripId: number;
  routeId: number;
  lineId: number;
  lineNumber: string;
  routeName: string;

  externalRunId: number | null;
  externalVariantId: number | null;

  fromStopId: number;
  fromStopName: string;

  toStopId: number;
  toStopName: string;

  departureTime: string;
  arrivalTime: string;

  departureAt: string;
  arrivalAt: string;

  durationMinutes: number;
  serviceDate: string;

  departurePendingAfterPlan: boolean;
};

export type ConnectionSearchResponse = {
  date: string;
  count: number;
  connections: SelectedConnection[];
};

export interface PassengerTripStopDto {
  routeStopId: number;
  stopId: number;
  stopName: string;
  sequence: number;

  latitude: number;
  longitude: number;

  isActive: boolean;

  arrivalAt: string;
  departureAt: string;

  canBoard: boolean;

  actualArrivalAt: string | null;
  actualDepartureAt: string | null;

  arrivalDelayMinutes: number | null;
  departureDelayMinutes: number | null;

  estimatedArrivalAt: string | null;
  estimatedDepartureAt: string | null;
}

export interface PassengerTripDetailsDto {
  scheduledTripId: number;
  routeId: number;
  lineId: number;

  lineNumber: string;
  routeName: string;

  serviceDate: string;

  isComplete: boolean;

  stops: PassengerTripStopDto[];

  geometry: RouteGeometryDto | null;

  tripStatus: 'Scheduled' | 'InProgress';

  lastRecordedDelayMinutes: number | null;
}

export interface RouteGeometrySegmentDto {
  fromRouteStopId: number;
  toRouteStopId: number;
  distanceMeters: number;
  coordinates: number[][];
}

export interface RouteGeometryDto {
  routeId: number;
  distanceMeters: number;
  segments: RouteGeometrySegmentDto[];
}
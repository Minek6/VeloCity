export interface MapStopDto {
  id: number;
  name: string;
  latitude: number;
  longitude: number;
}

export interface StopArrivalDto {
  scheduledTripId: number;
  routeStopId: number;
  lineNumber: string;
  destinationName: string;
  isTerminal: boolean;
  serviceDate: string;
  arrivalAt: string;
  arrivalTime: string;
  minutesUntilArrival: number | null;
  isAtStop: boolean;
}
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
};

export type ConnectionSearchResponse = {
  date: string;
  count: number;
  connections: SelectedConnection[];
};
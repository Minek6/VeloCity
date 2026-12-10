import React from 'react';

import {
  StyleSheet,
  Text,
  View,
} from 'react-native';

import {
  Map,
  Camera,
  GeoJSONSource,
  Layer,
} from '@maplibre/maplibre-react-native';

import type {
  PassengerTripStopDto,
  RouteGeometryDto,
  RouteGeometrySegmentDto,
} from '../types/connections';

type MapStop = Pick<
  PassengerTripStopDto,
  | 'routeStopId'
  | 'stopName'
  | 'latitude'
  | 'longitude'
>;

type Props = {
  stops: MapStop[];
  geometry?: RouteGeometryDto | null;
};

export default function TripRouteMap({
  stops,
  geometry,
}: Props) {

  const validStops = stops.filter(stop =>
    Number.isFinite(stop.latitude) &&
    Number.isFinite(stop.longitude) &&
    Math.abs(stop.latitude) <= 90 &&
    Math.abs(stop.longitude) <= 180 &&
    (stop.latitude !== 0 ||
      stop.longitude !== 0),
  );

  if (validStops.length === 0) {
    return (
      <Text style={styles.info}>
        Brak współrzędnych przystanków.
      </Text>
    );
  }

  // Współrzędne samych przystanków.
  const stopCoordinates = validStops.map(stop => [
    stop.longitude,
    stop.latitude,
  ]);

  // Wybieramy odcinki odpowiadające
  // przystankom wybranej podróży.
  const selectedSegments:
    RouteGeometrySegmentDto[] = [];

  let hasCompleteGeometry =
    Boolean(geometry) && stops.length >= 2;

  for (let i = 0; i < stops.length - 1; i++) {

    const from = stops[i];

    const to = stops[i + 1];

    const segment = geometry?.segments.find(s =>
      s.fromRouteStopId === from.routeStopId &&
      s.toRouteStopId === to.routeStopId,
    );

    if (!segment || segment.coordinates.length < 2) {
      hasCompleteGeometry = false;
      break;
    }

    selectedSegments.push(segment);
  }

  // Geometria drogowa albo linie zastępcze.
  const routeCoordinates = hasCompleteGeometry
    ? selectedSegments.map(s => s.coordinates)
    : [stopCoordinates];

  const route = {
    type: 'Feature' as const,
    geometry: {
      type: 'MultiLineString' as const,
      coordinates: routeCoordinates,
    },
    properties: {},
  };

  const points = {
    type: 'FeatureCollection' as const,
    features: validStops.map(stop => ({
        type: 'Feature' as const,

        geometry: {
        type: 'Point' as const,
        coordinates: [
            stop.longitude,
            stop.latitude,
        ],
        },

        properties: {
        name: stop.stopName,

        stopType:
            stop.routeStopId === stops[0]?.routeStopId
            ? 'start'
            : stop.routeStopId === stops[stops.length - 1]?.routeStopId
                ? 'end'
                : 'intermediate',
        },
    })),
    };

  const center: [number, number] = [
    validStops.reduce(
      (sum, stop) => sum + stop.longitude, 0,
    ) / validStops.length,

    validStops.reduce(
      (sum, stop) => sum + stop.latitude, 0,
    ) / validStops.length,
  ];

  return (
    <View>

      <View style={styles.container}>

        <Map
          style={styles.map}
          mapStyle="https://tiles.openfreemap.org/styles/liberty">

          <Camera
            minZoom={10}
            maxZoom={22}
            initialViewState={{
              center,
              zoom: 15,
            }}
          />

          {stopCoordinates.length >= 2 && (

            <GeoJSONSource
              id="trip-route"
              data={route}>

              <Layer
                id="trip-route-outline"
                type="line"
                layout={{
                  'line-cap': 'round',
                  'line-join': 'round',
                }}
                paint={{
                  'line-color': '#FFFFFF',
                  'line-width': 8,
                }}
              />

              <Layer
                id="trip-route-line"
                type="line"
                layout={{
                  'line-cap': 'round',
                  'line-join': 'round',
                }}
                paint={{
                  'line-color': '#346699',
                  'line-width': 5,
                  ...(hasCompleteGeometry
                    ? {}
                    : {
                        'line-dasharray': [2, 2],
                      }),
                }}
              />

            </GeoJSONSource>

          )}

          <GeoJSONSource
            id="trip-stops"
            data={points}>

            {/* Przystanki pośrednie */}
            <Layer
                id="trip-stop-points"
                type="circle"
                filter={['==', ['get', 'stopType'], 'intermediate']}
                paint={{
                'circle-radius': 5,
                'circle-color': '#FFFFFF',
                'circle-stroke-width': 3,
                'circle-stroke-color': '#346699',
                }}
            />

            {/* Początek i koniec podróży */}
            <Layer
                id="trip-endpoints"
                type="circle"
                filter={['!=', ['get', 'stopType'], 'intermediate']}
                paint={{
                'circle-radius': 12,
                'circle-color': [
                    'match',
                    ['get', 'stopType'],
                    'start', '#16A34A',
                    'end', '#DC2626',
                    '#346699',
                ],
                'circle-stroke-width': 3,
                'circle-stroke-color': '#FFFFFF',
                }}
            />

            {/* Oznaczenia A i B */}
            <Layer
                id="trip-endpoint-labels"
                type="symbol"
                filter={['!=', ['get', 'stopType'], 'intermediate']}
                layout={{
                'text-field': [
                    'match',
                    ['get', 'stopType'],
                    'start', 'A',
                    'end', 'B',
                    '',
                ],
                'text-size': 13,
                'text-font': ['Noto Sans Regular'],
                'text-allow-overlap': true,
                'text-ignore-placement': true,
                }}
                paint={{
                'text-color': '#FFFFFF',
                }}
            />

            </GeoJSONSource>

        </Map>

      </View>

      <Text style={styles.info}>
        {hasCompleteGeometry
          ? 'Wyznaczony przebieg trasy'
          : 'Schemat przebiegu trasy pomiędzy przystankami'}
      </Text>

    </View>
  );
}

const styles = StyleSheet.create({
  container: {
    height: 280,
    borderRadius: 12,
    overflow: 'hidden',
    marginTop: 12,
  },

  map: {
    flex: 1,
  },

  info: {
    fontSize: 12,
    color: '#64748B',
    marginVertical: 8,
  },
});
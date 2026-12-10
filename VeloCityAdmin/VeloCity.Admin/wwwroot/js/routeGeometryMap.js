import * as maplibregl from
    "https://unpkg.com/maplibre-gl@6.19.0/dist/maplibre-gl.mjs";

export function render(element, geometry, waypoints, stopDetails = []) {

    const map = new maplibregl.Map({
        container: element,
        style: "https://tiles.openfreemap.org/styles/liberty",
        center: [20.697, 49.621],
        zoom: 13
    });

    const stopDetailsById = new Map(
        stopDetails.map(stop => [
            stop.routeStopId,
            stop
        ])
    );

    map.addControl(
        new maplibregl.NavigationControl(),
        "top-right"
    );

    map.on("load", () => {

        const coordinates = geometry.segments
            .map(segment => segment.coordinates);

        map.addSource("route", {
            type: "geojson",
            data: {
                type: "Feature",
                properties: {},
                geometry: {
                    type: "MultiLineString",
                    coordinates: coordinates
                }
            }
        });

        map.addLayer({
            id: "route-outline",
            type: "line",
            source: "route",
            layout: {
                "line-cap": "round",
                "line-join": "round"
            },
            paint: {
                "line-color": "#FFFFFF",
                "line-width": 9
            }
        });

        map.addLayer({
            id: "route-line",
            type: "line",
            source: "route",
            layout: {
                "line-cap": "round",
                "line-join": "round"
            },
            paint: {
                "line-color": "#346699",
                "line-width": 5
            }
        });

        const bounds = new maplibregl.LngLatBounds();

        coordinates.forEach(segment => {
            segment.forEach(point => {
                bounds.extend(point);
            });
        });

        waypoints.forEach((point, index) => {

            const isStart = index === 0;

            const isEnd =
                index === waypoints.length - 1;

            const marker = document.createElement("div");

            marker.style.width =
                isStart || isEnd ? "26px" : "13px";

            marker.style.height = marker.style.width;

            marker.style.borderRadius = "50%";

            marker.style.border = "3px solid white";

            marker.style.boxShadow =
                "0 1px 4px rgba(0,0,0,0.35)";

            marker.style.backgroundColor =
                isStart ? "#16A34A"
                    : isEnd ? "#DC2626"
                        : "#346699";

            marker.style.color = "#FFFFFF";
            marker.style.fontWeight = "bold";
            marker.style.display = "flex";
            marker.style.alignItems = "center";
            marker.style.justifyContent = "center";

            marker.textContent =
                isStart ? "A" : isEnd ? "B" : "";

            const mapMarker = new maplibregl.Marker({
                element: marker
            })
                .setLngLat([
                    point.longitude,
                    point.latitude
                ]);

            const stop = stopDetailsById.get(
                point.routeStopId
            );

            if (stop) {
                const content = document.createElement("div");

                const title = document.createElement("strong");
                title.textContent = stop.stopName;

                const arrival = document.createElement("div");
                arrival.textContent =
                    `Przyjazd: ${stop.arrivalTime}`;

                const departure = document.createElement("div");
                departure.textContent =
                    `Odjazd: ${stop.departureTime}`;

                content.append(
                    title,
                    arrival,
                    departure
                );

                marker.style.cursor = "pointer";

                mapMarker.setPopup(
                    new maplibregl.Popup({
                        offset: 15
                    }).setDOMContent(content)
                );
            }

            mapMarker.addTo(map);

            bounds.extend([
                point.longitude,
                point.latitude
            ]);
        });

        if (!bounds.isEmpty()) {
            map.fitBounds(bounds, {
                padding: 50,
                maxZoom: 16,
                duration: 0
            });
        }

    });

    // Usunięcie mapy po opuszczeniu komponentu.
    const observer = new MutationObserver(() => {

        if (!element.isConnected) {
            observer.disconnect();
            map.remove();
        }

    });

    observer.observe(document.body, {
        childList: true,
        subtree: true
    });
}
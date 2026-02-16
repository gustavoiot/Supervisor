using System.Globalization;

namespace Supervisor.Core.Services;

public static class SupervisorMapHtmlBuilder
{
    public static string BuildInteractive(double defaultCenterLat = -22.0, double defaultCenterLon = -49.0)
    {
        return $$"""
<!DOCTYPE html>
<html>
<head>
  <meta charset='utf-8' />
  <meta name='viewport' content='width=device-width, initial-scale=1.0' />
  <link rel='stylesheet' href='https://unpkg.com/leaflet@1.9.4/dist/leaflet.css'/>
  <script src='https://unpkg.com/leaflet@1.9.4/dist/leaflet.js'></script>
  <style>
    html, body, #map { height:100%; margin:0; padding:0; background:#101820; }
  </style>
</head>
<body>
  <div id='map'></div>
  <script>
    var map = L.map('map').setView([{{ToInv(defaultCenterLat)}},{{ToInv(defaultCenterLon)}}], 12);
    var streetLayer = L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', { maxZoom: 19 });
    var satelliteLayer = L.tileLayer('https://server.arcgisonline.com/ArcGIS/rest/services/World_Imagery/MapServer/tile/{z}/{y}/{x}', { maxZoom: 19 });
    satelliteLayer.addTo(map);
    var equipmentMarkers = {};

    window.supervisorSetBaseLayer = function(mode) {
      if ((mode || '').toLowerCase() === 'satellite') {
        if (map.hasLayer(streetLayer)) map.removeLayer(streetLayer);
        if (!map.hasLayer(satelliteLayer)) satelliteLayer.addTo(map);
        return;
      }
      if (map.hasLayer(satelliteLayer)) map.removeLayer(satelliteLayer);
      if (!map.hasLayer(streetLayer)) streetLayer.addTo(map);
    };

    function buildPopup(item) {
      return 'Equip: ' + (item.equipmentId || '-') +
             '<br/>Tipo: ' + (item.sourceMessageType || '-') +
             '<br/>Estado: ' + (item.state || '-') +
             '<br/>Rumo: ' + (item.heading || '-') +
             '<br/>Hora: ' + (item.lastSeen || '-');
    }

    function upsertMarker(item) {
      var id = item.equipmentId;
      if (!id) return;

      var color = (item.sourceMessageType || '').toUpperCase() === 'ZIG1Q' ? '#ffb703' : '#8ecae6';
      var latlng = [item.latitude, item.longitude];
      var marker = equipmentMarkers[id];

      if (!marker) {
        marker = L.circleMarker(latlng, { radius: 8, color: color }).addTo(map);
        equipmentMarkers[id] = marker;
      } else {
        marker.setLatLng(latlng);
        marker.setStyle({ color: color });
      }

      marker.bindPopup(buildPopup(item));
    }

    function removeMissing(activeIds) {
      Object.keys(equipmentMarkers).forEach(function(id) {
        if (activeIds.indexOf(id) >= 0) return;
        map.removeLayer(equipmentMarkers[id]);
        delete equipmentMarkers[id];
      });
    }

    function autoFit() {
      var markers = Object.values(equipmentMarkers);
      if (!markers.length) return;
      if (markers.length === 1) {
        map.setView(markers[0].getLatLng(), 16);
        return;
      }
      var group = L.featureGroup(markers);
      map.fitBounds(group.getBounds(), { padding: [30, 30], maxZoom: 17 });
    }

    window.supervisorUpdatePositions = function(items) {
      if (!Array.isArray(items)) return;
      var activeIds = [];
      items.forEach(function(item) {
        if (typeof item.latitude !== 'number' || typeof item.longitude !== 'number') return;
        upsertMarker(item);
        if (item.equipmentId) activeIds.push(item.equipmentId);
      });
      removeMissing(activeIds);
      autoFit();
    };
  </script>
</body>
</html>
""";
    }

    private static string ToInv(double value)
    {
        return value.ToString("0.000000", CultureInfo.InvariantCulture);
    }
}

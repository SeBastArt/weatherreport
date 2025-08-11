#!/bin/sh

# InfluxDB Seed Script
# This script seeds InfluxDB with sample weather data from multiple sensors
# Uses environment variables for configuration

set -e  # Exit on any error

# Default values (can be overridden by environment variables)
INFLUX_URL="${INFLUX_URL:-http://influxdb:8086}"
INFLUXDB_ADMIN_TOKEN="${INFLUXDB_ADMIN_TOKEN:-}"
INFLUXDB_ORG="${INFLUXDB_ORG:-organization}"
INFLUXDB_BUCKET="${INFLUXDB_BUCKET:-bucket}"

# Color codes for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

log_info() {
    echo "${GREEN}[INFO]${NC} $1"
}

log_warn() {
    echo "${YELLOW}[WARN]${NC} $1"
}

log_error() {
    echo "${RED}[ERROR]${NC} $1"
}

# Validate required environment variables
if [ -z "$INFLUXDB_ADMIN_TOKEN" ]; then
    log_error "INFLUXDB_ADMIN_TOKEN environment variable is required"
    exit 1
fi

log_info "Starting InfluxDB seed process..."
log_info "InfluxDB URL: $INFLUX_URL"
log_info "Organization: $INFLUXDB_ORG"
log_info "Bucket: $INFLUXDB_BUCKET"

# Install curl if not available
if ! command -v curl >/dev/null 2>&1; then
    log_info "Installing curl..."
    apk add --no-cache curl
fi

# Wait for InfluxDB to be ready
log_info "Waiting for InfluxDB to be ready..."
RETRY_COUNT=0
MAX_RETRIES=30

while [ $RETRY_COUNT -lt $MAX_RETRIES ]; do
    if curl -s "$INFLUX_URL/health" | grep -q "pass"; then
        log_info "InfluxDB is ready!"
        break
    fi
    
    RETRY_COUNT=$((RETRY_COUNT + 1))
    log_warn "InfluxDB not ready yet, retrying in 2 seconds... ($RETRY_COUNT/$MAX_RETRIES)"
    sleep 2
done

if [ $RETRY_COUNT -eq $MAX_RETRIES ]; then
    log_error "Timeout waiting for InfluxDB to be ready"
    exit 1
fi

# Check if data already exists
log_info "Checking for existing data..."
EXISTING_DATA=$(curl -s -X POST "$INFLUX_URL/api/v2/query" \
    -H "Authorization: Token $INFLUXDB_ADMIN_TOKEN" \
    -H "Content-Type: application/vnd.flux" \
    -d "from(bucket: \"$INFLUXDB_BUCKET\") |> range(start: -7d) |> limit(n:1)" 2>/dev/null || echo '')

if echo "$EXISTING_DATA" | grep -q '"_value"'; then
    log_warn "Data already exists in bucket '$INFLUXDB_BUCKET', skipping seed."
    exit 0
fi

# Clear existing data (if any)
log_info "Clearing any existing data..."
CURRENT_DATE=$(date -u +%Y-%m-%dT%H:%M:%SZ)
curl -s -X POST "$INFLUX_URL/api/v2/delete?org=$INFLUXDB_ORG&bucket=$INFLUXDB_BUCKET" \
    -H "Authorization: Token $INFLUXDB_ADMIN_TOKEN" \
    -H "Content-Type: application/json" \
    --data "{\"start\":\"1970-01-01T00:00:00Z\",\"stop\":\"$CURRENT_DATE\"}" || {
    log_warn "Failed to clear existing data (this is normal if no data exists)"
}

# Generate and insert seed data
log_info "Generating seed data..."
CURRENT_TIMESTAMP=$(date +%s)

# Device EUIs for different sensor types
DEVICE_EUIS="0004A30B001FB02B 0004A30B001FDC0B A84041000181854C 0025CA0A00000476 0004A30B002240C2"

# Generate data for the last 24 hours (every hour)
for HOURS_AGO in 23 22 21 20 19 18 17 16 15 14 13 12 11 10 9 8 7 6 5 4 3 2 1 0; do
    TIMESTAMP=$((CURRENT_TIMESTAMP - HOURS_AGO * 3600))
    TIMESTAMP_NS=$((TIMESTAMP * 1000000000))
    
    # Different temperature ranges for day/night simulation
    if [ $HOURS_AGO -lt 12 ]; then
        TEMP_BASE=23  # Daytime temperature base
    else
        TEMP_BASE=18  # Nighttime temperature base
    fi
    
    DEVICE_COUNTER=0
    for EUI in $DEVICE_EUIS; do
        # Add some variation to temperature and humidity
        TEMP_VARIATION=$((DEVICE_COUNTER % 5 - 2))
        HUMIDITY_VARIATION=$((DEVICE_COUNTER % 10 - 5))
        
        TEMPERATURE=$((TEMP_BASE + TEMP_VARIATION))
        HUMIDITY=$((60 + HUMIDITY_VARIATION))
        BATTERY="3.7"
        
        # Create line protocol data
        LINE_DATA="weather,dev_eui=$EUI Temperature=$TEMPERATURE,Humidity=$HUMIDITY,Battery=$BATTERY $TIMESTAMP_NS"
        
        # Write data to InfluxDB
        if curl -s -X POST "$INFLUX_URL/api/v2/write?org=$INFLUXDB_ORG&bucket=$INFLUXDB_BUCKET&precision=ns" \
            -H "Authorization: Token $INFLUXDB_ADMIN_TOKEN" \
            --data-raw "$LINE_DATA"; then
            log_info "✓ Wrote data for device $EUI at $HOURS_AGO hours ago (T:${TEMPERATURE}°C, H:${HUMIDITY}%)"
        else
            log_error "✗ Failed to write data for device $EUI"
        fi
        
        DEVICE_COUNTER=$((DEVICE_COUNTER + 1))
    done
done

log_info "Seed completed successfully!"
log_info "Data has been inserted for $(echo $DEVICE_EUIS | wc -w) devices across 24 time points (hourly data)"
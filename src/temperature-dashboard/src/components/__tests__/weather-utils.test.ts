// Weather utility function tests

describe('Weather Utilities', () => {
    describe('Temperature Calculations', () => {
        it('should calculate average temperature correctly', () => {
            const temperatures = [20.5, 21.2, 22.8, 19.9, 23.1]
            const average = temperatures.reduce((sum, temp) => sum + temp, 0) / temperatures.length

            expect(average).toBeCloseTo(21.5, 1)
        })

        it('should find min and max temperatures', () => {
            const temperatures = [20.5, 21.2, 22.8, 19.9, 23.1]
            const min = Math.min(...temperatures)
            const max = Math.max(...temperatures)

            expect(min).toBe(19.9)
            expect(max).toBe(23.1)
        })

        it('should format temperature to one decimal place', () => {
            const temp = 21.456789
            const formatted = Number(temp.toFixed(1))

            expect(formatted).toBe(21.5)
        })

        it('should handle empty temperature array', () => {
            const temperatures: number[] = []

            expect(temperatures.length).toBe(0)
            expect(Math.min(...temperatures)).toBe(Infinity)
            expect(Math.max(...temperatures)).toBe(-Infinity)
        })
    })

    describe('UTC Time Handling', () => {
        it('should correctly parse UTC dates from API', () => {
            const utcDateString = '2025-08-06T12:00:00Z'
            const date = new Date(utcDateString)

            expect(date.getUTCHours()).toBe(12)
            expect(date.getUTCMinutes()).toBe(0)
        })

        it('should find entries closest to noon (12:00 UTC)', () => {
            const testEntries = [
                {dateTime: '2025-08-06T09:00:00Z', temperature: 20},
                {dateTime: '2025-08-06T12:00:00Z', temperature: 24}, // Exact noon
                {dateTime: '2025-08-06T15:00:00Z', temperature: 26},
                {dateTime: '2025-08-06T18:00:00Z', temperature: 23}
            ]

            const noonEntry = testEntries.reduce((prev, curr) => {
                const prevDiff = Math.abs(new Date(prev.dateTime).getUTCHours() - 12)
                const currDiff = Math.abs(new Date(curr.dateTime).getUTCHours() - 12)
                return currDiff < prevDiff ? curr : prev
            })

            expect(noonEntry.dateTime).toBe('2025-08-06T12:00:00Z')
            expect(noonEntry.temperature).toBe(24)
        })

        it('should handle date grouping by day', () => {
            const entries = [
                {dateTime: '2025-08-06T09:00:00Z', temperature: 20},
                {dateTime: '2025-08-06T15:00:00Z', temperature: 24},
                {dateTime: '2025-08-07T12:00:00Z', temperature: 22},
            ]

            const grouped = entries.reduce((acc, entry) => {
                const date = new Date(entry.dateTime).toISOString().split('T')[0]
                if (!acc[date]) acc[date] = []
                acc[date].push(entry)
                return acc
            }, {} as { [date: string]: typeof entries })

            expect(Object.keys(grouped)).toHaveLength(2)
            expect(grouped['2025-08-06']).toHaveLength(2)
            expect(grouped['2025-08-07']).toHaveLength(1)
        })
    })

    describe('Weather Icon Mapping', () => {
        const weatherIconMap: Record<string, string> = {
            '01d': 'sun',
            '01n': 'moon',
            '02d': 'cloud-sun',
            '02n': 'cloud-moon',
            '03d': 'cloudy',
            '03n': 'cloudy',
            '04d': 'cloud',
            '04n': 'cloud',
            '09d': 'cloud-drizzle',
            '09n': 'cloud-drizzle',
            '10d': 'cloud-rain',
            '10n': 'cloud-moon-rain',
            '11d': 'cloud-lightning',
            '11n': 'cloud-lightning',
            '13d': 'cloud-snow',
            '13n': 'cloud-snow',
            '50d': 'cloud-fog',
            '50n': 'cloud-fog'
        }

        it('should map weather icons correctly', () => {
            expect(weatherIconMap['01d']).toBe('sun')
            expect(weatherIconMap['01n']).toBe('moon')
            expect(weatherIconMap['10d']).toBe('cloud-rain')
            expect(weatherIconMap['10n']).toBe('cloud-moon-rain')
        })

        it('should handle day and night variants', () => {
            // Clear sky
            expect(weatherIconMap['01d']).toBe('sun')
            expect(weatherIconMap['01n']).toBe('moon')

            // Rain
            expect(weatherIconMap['10d']).toBe('cloud-rain')
            expect(weatherIconMap['10n']).toBe('cloud-moon-rain')
        })

        it('should handle unknown icons gracefully', () => {
            const getIcon = (code: string) => weatherIconMap[code] || 'sun'

            expect(getIcon('unknown')).toBe('sun')
            expect(getIcon('99z')).toBe('sun')
        })
    })

    describe('Data Validation', () => {
        it('should validate temperature range', () => {
            const isValidTemperature = (temp: number) => {
                return temp >= -50 && temp <= 60 // Reasonable range for weather
            }

            expect(isValidTemperature(25)).toBe(true)
            expect(isValidTemperature(-30)).toBe(true)
            expect(isValidTemperature(50)).toBe(true)
            expect(isValidTemperature(-100)).toBe(false)
            expect(isValidTemperature(100)).toBe(false)
        })

        it('should validate humidity range', () => {
            const isValidHumidity = (humidity: number) => {
                return humidity >= 0 && humidity <= 100
            }

            expect(isValidHumidity(65)).toBe(true)
            expect(isValidHumidity(0)).toBe(true)
            expect(isValidHumidity(100)).toBe(true)
            expect(isValidHumidity(-10)).toBe(false)
            expect(isValidHumidity(150)).toBe(false)
        })

        it('should validate wind speed', () => {
            const isValidWindSpeed = (windSpeed: number) => {
                return windSpeed >= 0 && windSpeed <= 200 // m/s, hurricane max ~90 m/s
            }

            expect(isValidWindSpeed(3.2)).toBe(true)
            expect(isValidWindSpeed(0)).toBe(true)
            expect(isValidWindSpeed(50)).toBe(true)
            expect(isValidWindSpeed(-5)).toBe(false)
            expect(isValidWindSpeed(300)).toBe(false)
        })
    })
})
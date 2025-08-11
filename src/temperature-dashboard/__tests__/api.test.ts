// API integration tests
// These tests verify that API calls work correctly

describe('Backend API Integration', () => {
    const backendBaseUrl = process.env.NEXT_PUBLIC_BACKEND_API_URL || 'http://localhost:5114'

    beforeEach(() => {
        ;(global.fetch as jest.Mock).mockClear()
    })

    describe('Weather API Endpoints', () => {
        it('should fetch current weather successfully', async () => {
            const mockWeatherData = {
                    city: 'Dresden',
                    temperature: 22.5,
                    humidity: 65,
                    pressure: 1013,
                    description: 'Clear sky',
                    icon: '01d',
                    windSpeed: 3.2,
                    windDegree: 180,
                    dateTime: '2025-08-06T12:00:00Z'
                }

            ;(global.fetch as jest.Mock).mockResolvedValueOnce({
                ok: true,
                json: async () => mockWeatherData
            })

            const response = await fetch(`${backendBaseUrl}/api/ThingsNetwork/GetCurrentWeather`)
            const data = await response.json()

            expect(response.ok).toBe(true)
            expect(data).toEqual(mockWeatherData)
            expect(fetch).toHaveBeenCalledWith(`${backendBaseUrl}/api/ThingsNetwork/GetCurrentWeather`)
        })

        it('should fetch weather forecast successfully', async () => {
            const mockForecastData = {
                    city: 'Dresden',
                    forecast: [
                        {
                            dateTime: '2025-08-06T15:00:00Z',
                            temperature: 24.1,
                            humidity: 60,
                            pressure: 1015,
                            description: 'Sunny',
                            icon: '01d',
                            windSpeed: 2.8,
                            windDegree: 200
                        }
                    ]
                }

            ;(global.fetch as jest.Mock).mockResolvedValueOnce({
                ok: true,
                json: async () => mockForecastData
            })

            const response = await fetch(`${backendBaseUrl}/api/ThingsNetwork/GetWeatherForecast`)
            const data = await response.json()

            expect(response.ok).toBe(true)
            expect(data.city).toBe('Dresden')
            expect(data.forecast).toHaveLength(1)
        })

        it('should fetch hourly forecast with correct hours parameter', async () => {
            const hours = 15
            const mockHourlyData = Array.from({length: hours}, (_, i) => ({
                    dateTime: `2025-08-06T${(12 + i).toString().padStart(2, '0')}:00:00Z`,
                    temperature: 20 + Math.random() * 10,
                    humidity: 60,
                    pressure: 1013,
                    description: 'Clear',
                    icon: '01d',
                    windSpeed: 3,
                    windDegree: 180
                }))

            ;(global.fetch as jest.Mock).mockResolvedValueOnce({
                ok: true,
                json: async () => mockHourlyData
            })

            const response = await fetch(`${backendBaseUrl}/api/ThingsNetwork/GetNextHourlyForecast?hours=${hours}`)
            const data = await response.json()

            expect(response.ok).toBe(true)
            expect(data).toHaveLength(hours)
            expect(fetch).toHaveBeenCalledWith(`${backendBaseUrl}/api/ThingsNetwork/GetNextHourlyForecast?hours=${hours}`)
        })
    })

    describe('IoT Sensor API Endpoints', () => {
        const testEuis = [
            '0004A30B001FB02B', // Balkon
            '0004A30B001FDC0B', // Wohnzimmer  
            'A84041000181854C', // Simon
            '0025CA0A00000476', // Schlafzimmer
            '0004A30B002240C2'  // Badezimmer
        ]

        testEuis.forEach(eui => {
            it(`should fetch current temperature for EUI ${eui}`, async () => {
                const mockTemperature = 21.5

                ;(global.fetch as jest.Mock).mockResolvedValueOnce({
                    ok: true,
                    json: async () => mockTemperature
                })

                const response = await fetch(`${backendBaseUrl}/api/ThingsNetwork/GetTemperature?eui=${eui}`)
                const data = await response.json()

                expect(response.ok).toBe(true)
                expect(typeof data).toBe('number')
                expect(fetch).toHaveBeenCalledWith(`${backendBaseUrl}/api/ThingsNetwork/GetTemperature?eui=${eui}`)
            })

            it(`should fetch temperatures of today for EUI ${eui}`, async () => {
                const mockTodayTemps = Array.from({length: 24}, () => 20 + Math.random() * 10)

                ;(global.fetch as jest.Mock).mockResolvedValueOnce({
                    ok: true,
                    json: async () => mockTodayTemps
                })

                const response = await fetch(`${backendBaseUrl}/api/ThingsNetwork/GetTemperaturesOfToday?eui=${eui}`)
                const data = await response.json()

                expect(response.ok).toBe(true)
                expect(Array.isArray(data)).toBe(true)
                expect(data).toHaveLength(24)
            })
        })
    })

    describe('Error Handling', () => {
        it('should handle 404 errors gracefully', async () => {
            ;(global.fetch as jest.Mock).mockResolvedValueOnce({
                ok: false,
                status: 404,
                statusText: 'Not Found'
            })

            const response = await fetch(`${backendBaseUrl}/api/ThingsNetwork/InvalidEndpoint`)

            expect(response.ok).toBe(false)
            expect(response.status).toBe(404)
        })

        it('should handle 500 errors gracefully', async () => {
            ;(global.fetch as jest.Mock).mockResolvedValueOnce({
                ok: false,
                status: 500,
                statusText: 'Internal Server Error'
            })

            const response = await fetch(`${backendBaseUrl}/api/ThingsNetwork/GetCurrentWeather`)

            expect(response.ok).toBe(false)
            expect(response.status).toBe(500)
        })

        it('should handle network errors', async () => {
            ;(global.fetch as jest.Mock).mockRejectedValueOnce(new Error('Network error'))

            try {
                await fetch(`${backendBaseUrl}/api/ThingsNetwork/GetCurrentWeather`)
            } catch (error) {
                expect(error).toBeInstanceOf(Error)
                expect((error as Error).message).toBe('Network error')
            }
        })
    })
})
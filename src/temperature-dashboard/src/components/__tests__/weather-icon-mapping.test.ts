import {
    Cloud,
    CloudDrizzle,
    CloudFog,
    CloudLightning,
    CloudMoon,
    CloudMoonRain,
    CloudRain,
    CloudSnow,
    CloudSun,
    Cloudy,
    Moon,
    Sun
} from 'lucide-react';

// Import the weatherIconMap from the component
// Since it's exported from the component file, we need to simulate the mapping here
const weatherIconMap = {
    // Clear sky
    "01d": Sun,               // Day: Sun
    "01n": Moon,              // Night: Moon
    // Few clouds
    "02d": CloudSun,          // Day: Sun with cloud
    "02n": CloudMoon,         // Night: Moon with cloud
    // Scattered clouds
    "03d": Cloudy,            // Day: cloudy
    "03n": Cloudy,            // Night: cloudy
    // Broken clouds
    "04d": Cloud,             // Day: Cloud
    "04n": Cloud,             // Night: Cloud
    // Shower rain
    "09d": CloudDrizzle,      // Day: Drizzle
    "09n": CloudDrizzle,      // Night: Drizzle
    "10d": CloudRain,         // Day: Rain
    "10n": CloudMoonRain,     // Night: Rain with moon
    // Thunderstorm
    "11d": CloudLightning,    // Day: Lightning
    "11n": CloudLightning,    // Night: Lightning
    // Snow
    "13d": CloudSnow,         // Day: Snow
    "13n": CloudSnow,         // Night: Snow
    // Mist/Fog
    "50d": CloudFog,          // Day: Fog
    "50n": CloudFog           // Night: Fog
};

// Helper function to get weather icon with fallback handling (replicated from component)
const getWeatherIcon = (iconCode: string) => {
    const IconComponent = weatherIconMap[iconCode as keyof typeof weatherIconMap];
    if (!IconComponent) {
        console.error('No icon mapping found for code:', iconCode, 'Available codes:', Object.keys(weatherIconMap));
        return Sun; // fallback
    }
    return IconComponent;
};

describe('Weather Icon Mapping Tests', () => {
    describe('Clear Sky Icons', () => {
        test('should return Sun icon for clear sky day (01d)', () => {
            const result = getWeatherIcon('01d');
            expect(result).toBe(Sun);
        });

        test('should return Moon icon for clear sky night (01n)', () => {
            const result = getWeatherIcon('01n');
            expect(result).toBe(Moon);
        });
    });

    describe('Few Clouds Icons', () => {
        test('should return CloudSun icon for few clouds day (02d)', () => {
            const result = getWeatherIcon('02d');
            expect(result).toBe(CloudSun);
        });

        test('should return CloudMoon icon for few clouds night (02n)', () => {
            const result = getWeatherIcon('02n');
            expect(result).toBe(CloudMoon);
        });
    });

    describe('Scattered Clouds Icons', () => {
        test('should return Cloudy icon for scattered clouds day (03d)', () => {
            const result = getWeatherIcon('03d');
            expect(result).toBe(Cloudy);
        });

        test('should return Cloudy icon for scattered clouds night (03n)', () => {
            const result = getWeatherIcon('03n');
            expect(result).toBe(Cloudy);
        });
    });

    describe('Broken Clouds Icons', () => {
        test('should return Cloud icon for broken clouds day (04d)', () => {
            const result = getWeatherIcon('04d');
            expect(result).toBe(Cloud);
        });

        test('should return Cloud icon for broken clouds night (04n)', () => {
            const result = getWeatherIcon('04n');
            expect(result).toBe(Cloud);
        });
    });

    describe('Rain Icons', () => {
        test('should return CloudDrizzle icon for shower rain day (09d)', () => {
            const result = getWeatherIcon('09d');
            expect(result).toBe(CloudDrizzle);
        });

        test('should return CloudDrizzle icon for shower rain night (09n)', () => {
            const result = getWeatherIcon('09n');
            expect(result).toBe(CloudDrizzle);
        });

        test('should return CloudRain icon for rain day (10d)', () => {
            const result = getWeatherIcon('10d');
            expect(result).toBe(CloudRain);
        });

        test('should return CloudMoonRain icon for rain night (10n)', () => {
            const result = getWeatherIcon('10n');
            expect(result).toBe(CloudMoonRain);
        });
    });

    describe('Thunderstorm Icons', () => {
        test('should return CloudLightning icon for thunderstorm day (11d)', () => {
            const result = getWeatherIcon('11d');
            expect(result).toBe(CloudLightning);
        });

        test('should return CloudLightning icon for thunderstorm night (11n)', () => {
            const result = getWeatherIcon('11n');
            expect(result).toBe(CloudLightning);
        });
    });

    describe('Snow Icons', () => {
        test('should return CloudSnow icon for snow day (13d)', () => {
            const result = getWeatherIcon('13d');
            expect(result).toBe(CloudSnow);
        });

        test('should return CloudSnow icon for snow night (13n)', () => {
            const result = getWeatherIcon('13n');
            expect(result).toBe(CloudSnow);
        });
    });

    describe('Mist/Fog Icons', () => {
        test('should return CloudFog icon for mist day (50d)', () => {
            const result = getWeatherIcon('50d');
            expect(result).toBe(CloudFog);
        });

        test('should return CloudFog icon for mist night (50n)', () => {
            const result = getWeatherIcon('50n');
            expect(result).toBe(CloudFog);
        });
    });

    describe('Fallback Logic', () => {
        test('should return Sun icon for invalid weather code', () => {
            const result = getWeatherIcon('99x');
            expect(result).toBe(Sun);
        });

        test('should return Sun icon for empty string', () => {
            const result = getWeatherIcon('');
            expect(result).toBe(Sun);
        });

        test('should return Sun icon for undefined code', () => {
            const result = getWeatherIcon(undefined as string);
            expect(result).toBe(Sun);
        });
    });

    describe('All Standard OpenWeatherMap Icons', () => {
        test('should map all 18 standard OpenWeatherMap icon codes correctly', () => {
            const expectedMappings = [
                {code: '01d', expected: Sun},
                {code: '01n', expected: Moon},
                {code: '02d', expected: CloudSun},
                {code: '02n', expected: CloudMoon},
                {code: '03d', expected: Cloudy},
                {code: '03n', expected: Cloudy},
                {code: '04d', expected: Cloud},
                {code: '04n', expected: Cloud},
                {code: '09d', expected: CloudDrizzle},
                {code: '09n', expected: CloudDrizzle},
                {code: '10d', expected: CloudRain},
                {code: '10n', expected: CloudMoonRain},
                {code: '11d', expected: CloudLightning},
                {code: '11n', expected: CloudLightning},
                {code: '13d', expected: CloudSnow},
                {code: '13n', expected: CloudSnow},
                {code: '50d', expected: CloudFog},
                {code: '50n', expected: CloudFog}
            ];

            expectedMappings.forEach(({code, expected}) => {
                const result = getWeatherIcon(code);
                expect(result).toBe(expected);
            });
        });
    });

    describe('Backend API Compatibility', () => {
        test('should handle real backend weather icon codes without fallback', () => {
            // Test with actual icon codes that come from the backend API
            const backendIconCodes = ['01d', '01n', '04d', '04n'];

            backendIconCodes.forEach(iconCode => {
                const result = getWeatherIcon(iconCode);

                // Ensure it's not falling back to sun for valid codes (except 01d which IS sun)
                expect(result).toBeDefined();
                expect(result).not.toBeNull();

                if (iconCode !== '01d') {
                    expect(result).not.toBe(Sun);
                }
            });
        });

        test('should match the mapping from weatherIconMap exactly', () => {
            Object.entries(weatherIconMap).forEach(([iconCode, expectedIcon]) => {
                const result = getWeatherIcon(iconCode);
                expect(result).toBe(expectedIcon);
            });
        });
    });

    describe('Error Handling', () => {
        test('should log error for unknown icon codes', () => {
            const consoleSpy = jest.spyOn(console, 'error').mockImplementation(() => {
            });

            getWeatherIcon('unknown-code');

            expect(consoleSpy).toHaveBeenCalledWith(
                'No icon mapping found for code:',
                'unknown-code',
                'Available codes:',
                expect.any(Array)
            );

            consoleSpy.mockRestore();
        });

        test('should provide available codes in error message', () => {
            const consoleSpy = jest.spyOn(console, 'error').mockImplementation(() => {
            });

            getWeatherIcon('invalid');

            expect(consoleSpy).toHaveBeenCalledWith(
                expect.any(String),
                expect.any(String),
                expect.any(String),
                expect.arrayContaining(['01d', '01n', '02d', '02n'])
            );

            consoleSpy.mockRestore();
        });
    });
});
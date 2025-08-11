"use client"

import React, {useCallback, useEffect, useMemo, useState} from "react"
import {Area, AreaChart, CartesianGrid, XAxis, YAxis} from "recharts"
import {Card, CardContent, CardHeader, CardTitle} from "./ui/card"
import {
    Activity,
    Bed,
    Calendar,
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
    Home,
    LucideProps,
    Moon,
    ShowerHead,
    Sun,
    TreePine,
    User,
    Wind,
    X
} from "lucide-react";
import {ChartContainer, ChartTooltip, ChartTooltipContent} from "./ui/chart"

interface RoomData {
    hour: number;
    temp: number;
}

interface RoomInfo {
    name: string;
    eui: string;
    data: RoomData[];
    current: number;
    min: number;
    max: number;
    icon: React.ComponentType<React.SVGProps<SVGSVGElement>>;
    color: string;
    lightColor: string;
    textColor: string;
    chartColor: string;
    borderColor: string;
}

// --- Wetterdaten Typen ---
interface CurrentWeather {
    city: string;
    temperature: number;
    humidity: number;
    pressure: number;
    description: string;
    icon: string;
    windSpeed: number;
    windDegree: number;
    dateTime: string;
}

interface WeatherForecastEntry {
    dateTime: string;
    temperature: number;
    humidity: number;
    pressure: number;
    description: string;
    icon: string;
    windSpeed: number;
    windDegree: number;
}

interface WeatherForecast {
    city: string;
    forecast: WeatherForecastEntry[];
}

// --- Icon Mapping für OpenWeatherMap zu Lucide ---
// Ersetze in deiner Map:
const weatherIconMap: Record<string, React.ForwardRefExoticComponent<LucideProps & React.RefAttributes<SVGSVGElement>>> = {
    // Klarer Himmel
    "01d": Sun,               // Tag: Sonne
    "01n": Moon,              // Nacht: Mond
    // Wenige Wolken
    "02d": CloudSun,          // Tag: Sonne mit Wolke
    "02n": CloudMoon,         // Nacht: Mond mit Wolke
    // überwiegend bewölkt
    "03d": Cloudy,            // Tag: bewölkt
    "03n": Cloudy,            // Nacht: bewölkt
    // Bewölkt
    "04d": Cloud,             // Tag: Wolke
    "04n": Cloud,             // Nacht: Wolke
    // Regen
    "09d": CloudDrizzle,      // Tag: Nieselregen
    "09n": CloudDrizzle,      // Nacht: Nieselregen
    "10d": CloudRain,         // Tag: Regen
    "10n": CloudMoonRain,     // Nacht: Regen mit Mond
    // Gewitter
    "11d": CloudLightning,    // Tag: Gewitter
    "11n": CloudLightning,    // Nacht: Gewitter
    // Schnee
    "13d": CloudSnow,   // Tag: Schnee
    "13n": CloudSnow,   // Nacht: Schnee
    // Nebel
    "50d": CloudFog,          // Tag: Nebel
    "50n": CloudFog           // Nacht: Nebel
};

// Helper function to get weather icon with fallback handling
const getWeatherIcon = (iconCode: string) => {
    const IconComponent = weatherIconMap[iconCode];
    if (!IconComponent) {
        console.error('No icon mapping found for code:', iconCode, 'Available codes:', Object.keys(weatherIconMap));
        return Sun; // fallback
    }
    return IconComponent;
};

// Detailed Day View Modal Component
function DetailedDayView({
                             date,
                             forecast,
                             onClose
                         }: {
    date: string | null,
    forecast: WeatherForecast | null,
    onClose: () => void
}) {
    if (!date || !forecast) return null;

    // Get all forecast entries for the selected day - sorted by time like Frontend
    const selectedDayForecasts = forecast.forecast
        .filter(entry => {
            const entryDate = new Date(entry.dateTime).toISOString().split('T')[0];
            return entryDate === date;
        })
        .sort((a, b) => new Date(a.dateTime).getTime() - new Date(b.dateTime).getTime());

    // If no forecasts for the day, show the closest ones (for today or past dates)
    if (selectedDayForecasts.length === 0) {
        return null;
    }

    const dayName = new Date(date).toLocaleDateString("de-DE", {
        weekday: "long",
        day: "2-digit",
        month: "2-digit"
    });

    return (
        <div
            className="fixed inset-0 bg-black/50 backdrop-blur-sm z-50 flex items-end sm:items-center justify-center p-0 sm:p-4">
            <div
                className="bg-white rounded-t-3xl sm:rounded-3xl shadow-2xl w-full sm:max-w-2xl sm:w-full max-h-[85vh] sm:max-h-[90vh] overflow-hidden">
                {/* Header */}
                <div
                    className="flex items-center justify-between p-4 sm:p-6 border-b border-slate-200 bg-white sticky top-0 z-10">
                    <div className="flex items-center gap-3">
                        <div className="p-2 bg-blue-100 rounded-xl">
                            <Calendar className="h-5 w-5 sm:h-6 sm:w-6 text-blue-600"/>
                        </div>
                        <div>
                            <h2 className="text-lg sm:text-2xl font-bold text-slate-900">{dayName}</h2>
                            <p className="text-sm sm:text-base text-slate-600">Wettervorhersage im Tagesverlauf</p>
                        </div>
                    </div>
                    <button
                        onClick={onClose}
                        className="p-2 hover:bg-slate-100 rounded-xl transition-colors"
                    >
                        <X className="h-5 w-5 sm:h-6 sm:w-6 text-slate-600"/>
                    </button>
                </div>

                {/* Content - Timeline Layout */}
                <div className="p-4 sm:p-6 overflow-y-auto max-h-[calc(85vh-80px)] sm:max-h-[calc(90vh-120px)]">
                    <div className="space-y-3">
                        {selectedDayForecasts.map((entry, index) => {
                            const Icon = getWeatherIcon(entry.icon);
                            // Use UTC time directly like Frontend does - no timezone conversion
                            const dateObj = new Date(entry.dateTime);
                            const time = dateObj.getUTCHours().toString().padStart(2, '0') + ':' +
                                dateObj.getUTCMinutes().toString().padStart(2, '0');
                            const isFirst = index === 0;
                            const isLast = index === selectedDayForecasts.length - 1;

                            return (
                                <div key={index} className="relative">
                                    <div
                                        className="flex items-center gap-4 p-4 bg-slate-50 rounded-2xl hover:bg-slate-100 transition-all duration-200 border border-slate-100">
                                        {/* Timeline dot and time */}
                                        <div className="flex flex-col items-center min-w-[48px]">
                                            <div
                                                className={`w-3 h-3 rounded-full ${isFirst ? 'bg-green-400' : isLast ? 'bg-red-400' : 'bg-blue-400'} shadow-sm`}></div>
                                            <div className="text-sm font-bold text-slate-700 mt-2 text-center">
                                                {time}
                                            </div>
                                        </div>

                                        {/* Weather icon */}
                                        <div className="p-3 bg-white rounded-xl shadow-sm">
                                            <Icon className="h-8 w-8 text-amber-500"/>
                                        </div>

                                        {/* Weather info */}
                                        <div className="flex-1 min-w-0">
                                            <div className="flex items-center justify-between mb-1">
                                                <div className="text-xl font-bold text-slate-900">
                                                    {entry.temperature.toFixed(1)}°C
                                                </div>
                                                <div className="text-sm text-slate-500 flex items-center gap-1">
                                                    <Wind className="h-3 w-3"/>
                                                    {entry.windSpeed.toFixed(1)} m/s
                                                </div>
                                            </div>
                                            <div className="text-sm text-slate-600 capitalize mb-1">
                                                {entry.description}
                                            </div>
                                            <div className="text-xs text-slate-500">
                                                Luftfeuchtigkeit: {entry.humidity}%
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            );
                        })}
                    </div>

                    {/* Timeline end indicator */}
                    <div className="flex items-center justify-center mt-6 mb-2">
                        <div className="flex items-center gap-2 text-xs text-slate-400">
                            <div className="w-2 h-2 bg-slate-300 rounded-full"></div>
                            <span>Ende der Vorhersage</span>
                            <div className="w-2 h-2 bg-slate-300 rounded-full"></div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    );
}

// Responsive Hourly Forecast Component - Clean & Compact
function HourlyForecastTiles({
                                 forecast,
                             }: {
    forecast: WeatherForecastEntry[]
}) {
    if (forecast.length === 0) return null;

    return (
        <div className="flex gap-2 overflow-x-auto pb-3">
            {forecast.map((forecastItem, index) => {
                const Icon = getWeatherIcon(forecastItem.icon);
                const time = new Date(forecastItem.dateTime).toLocaleTimeString("de-DE", {
                    hour: "2-digit",
                    minute: "2-digit"
                });

                return (
                    <div key={index}
                         className="flex flex-col items-center min-w-[65px] p-2 bg-slate-50 rounded-xl hover:bg-slate-100 transition-colors flex-shrink-0">
                        <div className="text-xs font-medium text-slate-600 mb-1">{time}</div>
                        <div className="p-1 mb-1">
                            <Icon className="h-6 w-6 text-amber-500"/>
                        </div>
                        <div className="text-sm font-semibold text-slate-800">
                            {forecastItem.temperature.toFixed(0)}°
                        </div>
                    </div>
                );
            })}
        </div>
    );
}

export default function SmartHomeTemperature() {
    // All State declarations first
    const [roomsData, setRoomsData] = useState<{ [key: string]: RoomData[] }>({})
    const [currentTemps, setCurrentTemps] = useState<{ [key: string]: number }>({})
    const [loading, setLoading] = useState(true)
    const [currentWeather, setCurrentWeather] = useState<CurrentWeather | null>(null)
    const [weatherForecast, setWeatherForecast] = useState<WeatherForecast | null>(null)
    const [hourlyForecast, setHourlyForecast] = useState<WeatherForecastEntry[]>([])
    const [hourlyForecastCount] = useState(15)
    const [selectedDate, setSelectedDate] = useState<string | null>(null)
    const [showDetailedView, setShowDetailedView] = useState(false)
    const [configError, setConfigError] = useState<string | null>(null)

    // All memoized values next
    const roomConfigs = useMemo(() => [
        {
            name: "Balkon",
            eui: "0004A30B001FB02B",
            icon: TreePine,
            color: "bg-orange-500",
            lightColor: "bg-orange-50",
            textColor: "text-orange-600",
            chartColor: "#f97316",
            borderColor: "border-orange-200",
        },
        {
            name: "Wohnzimmer",
            eui: "0004A30B001FDC0B",
            icon: Home,
            color: "bg-emerald-500",
            lightColor: "bg-emerald-50",
            textColor: "text-emerald-600",
            chartColor: "#10b981",
            borderColor: "border-emerald-200",
        },
        {
            name: "Simon",
            eui: "A84041000181854C",
            icon: User,
            color: "bg-violet-500",
            lightColor: "bg-violet-50",
            textColor: "text-violet-600",
            chartColor: "#8b5cf6",
            borderColor: "border-violet-200",
        },
        {
            name: "Schlafzimmer",
            eui: "0025CA0A00000476",
            icon: Bed,
            color: "bg-blue-500",
            lightColor: "bg-blue-50",
            textColor: "text-blue-600",
            chartColor: "#3b82f6",
            borderColor: "border-blue-200",
        },
        {
            name: "Badezimmer",
            eui: "0004A30B002240C2",
            icon: ShowerHead,
            color: "bg-cyan-500",
            lightColor: "bg-cyan-50",
            textColor: "text-cyan-600",
            chartColor: "#06b6d4",
            borderColor: "border-cyan-200",
        },
    ], [])

    // Backend configuration
    const getRuntimeConfig = () => {
        if (typeof window !== 'undefined' && (window as unknown as Record<string, unknown>).__RUNTIME_CONFIG__) {
            return ((window as unknown as Record<string, unknown>).__RUNTIME_CONFIG__ as Record<string, string>).BACKEND_API_URL;
        }
        return process.env.NEXT_PUBLIC_BACKEND_API_URL;
    };

    const backendBaseUrl = getRuntimeConfig();

    // All useCallback hooks next
    const fetchCurrentTemperature = useCallback(async (eui: string): Promise<number> => {
        if (!backendBaseUrl) throw new Error('Backend URL not configured');
        const response = await fetch(`${backendBaseUrl}/api/ThingsNetwork/GetTemperature?eui=${eui}`)
        if (!response.ok) {
            throw new Error(`Failed to fetch current temperature for ${eui}: ${response.status} ${response.statusText}`)
        }
        return await response.json() as number
    }, [backendBaseUrl])

    const fetchTemperaturesOfToday = useCallback(async (eui: string): Promise<RoomData[]> => {
        if (!backendBaseUrl) throw new Error('Backend URL not configured');
        const response = await fetch(`${backendBaseUrl}/api/ThingsNetwork/GetTemperaturesOfToday?eui=${eui}`)
        if (!response.ok) {
            throw new Error(`Failed to fetch temperatures of today for ${eui}: ${response.status} ${response.statusText}`)
        }
        const temps = await response.json() as number[]
        return temps.map((temp: number, idx: number) => ({hour: idx, temp}))
    }, [backendBaseUrl])

    const fetchHourlyForecast = useCallback(async (hours: number) => {
        if (!backendBaseUrl) return;
        const res = await fetch(`${backendBaseUrl}/api/ThingsNetwork/GetNextHourlyForecast?hours=${hours}`)
        if (!res.ok) {
            throw new Error(`Failed to fetch hourly forecast: ${res.status} ${res.statusText}`)
        }
        const data = await res.json()
        setHourlyForecast(data)
    }, [backendBaseUrl])

    // All useEffect hooks last
    useEffect(() => {
        const backendUrl = getRuntimeConfig();
        if (!backendUrl || backendUrl === 'PLACEHOLDER_BACKEND_URL') {
            console.error('Backend API URL is not configured properly!');
            setConfigError('Backend API URL ist nicht konfiguriert!');
        } else {
            setConfigError(null);
        }
    }, []);

    useEffect(() => {
        if (!backendBaseUrl) return;

        const fetchWeather = async () => {
            const res = await fetch(`${backendBaseUrl}/api/ThingsNetwork/GetCurrentWeather`)
            if (!res.ok) {
                throw new Error(`Failed to fetch current weather: ${res.status} ${res.statusText}`)
            }
            const data = await res.json()
            setCurrentWeather(data)
        }
        const fetchForecast = async () => {
            const res = await fetch(`${backendBaseUrl}/api/ThingsNetwork/GetWeatherForecast`)
            if (!res.ok) {
                throw new Error(`Failed to fetch weather forecast: ${res.status} ${res.statusText}`)
            }
            const data = await res.json()
            setWeatherForecast(data)
        }
        const fetchHourly = async () => {
            await fetchHourlyForecast(hourlyForecastCount)
        }

        void Promise.all([
            fetchWeather(),
            fetchForecast(),
            fetchHourly()
        ])
    }, [backendBaseUrl, fetchHourlyForecast, hourlyForecastCount])

    useEffect(() => {
        const fetchAllData = async () => {
            if (!backendBaseUrl) return;

            const tempPromises = roomConfigs.map(room => fetchCurrentTemperature(room.eui))
            const dataPromises = roomConfigs.map(room => fetchTemperaturesOfToday(room.eui))

            const [currentTempsResults, roomsDataResults] = await Promise.all([
                Promise.all(tempPromises),
                Promise.all(dataPromises)
            ])

            const newCurrentTemps: { [key: string]: number } = {}
            roomConfigs.forEach((room, index) => {
                newCurrentTemps[room.name] = currentTempsResults[index]
            })
            setCurrentTemps(newCurrentTemps)

            const newRoomsData: { [key: string]: RoomData[] } = {}
            roomConfigs.forEach((room, index) => {
                newRoomsData[room.name] = roomsDataResults[index]
            })
            setRoomsData(newRoomsData)

            setLoading(false)
        }

        void fetchAllData()
    }, [backendBaseUrl, fetchCurrentTemperature, fetchTemperaturesOfToday, roomConfigs])

    useEffect(() => {
        const handleKeyDown = (e: KeyboardEvent) => {
            if (e.key === 'Escape' && showDetailedView) {
                setShowDetailedView(false);
                setSelectedDate(null);
            }
        };

        if (showDetailedView) {
            document.addEventListener('keydown', handleKeyDown);
            document.body.style.overflow = 'hidden';
        }

        return () => {
            document.removeEventListener('keydown', handleKeyDown);
            document.body.style.overflow = 'unset';
        };
    }, [showDetailedView]);

    // Early returns after all hooks
    if (configError) {
        return (
            <div className="min-h-screen bg-slate-50 p-4 md:p-6 lg:p-8">
                <div className="max-w-7xl mx-auto space-y-8">
                    <div className="text-center space-y-3">
                        <h1 className="text-4xl md:text-5xl font-bold text-red-900 tracking-tight">Konfigurationsfehler</h1>
                        <p className="text-lg text-red-600 font-medium">{configError}</p>
                    </div>
                </div>
            </div>
        );
    }

    // Build rooms array with live data only
    const rooms: RoomInfo[] = roomConfigs.map(config => {
        const roomData = roomsData[config.name] || []
        const currentTemp = currentTemps[config.name]

        return {
            ...config,
            data: roomData,
            current: currentTemp ? Number(currentTemp.toFixed(1)) : 0,
            min: roomData.length > 0 ? Math.min(...roomData.map((d) => d.temp)) : 0,
            max: roomData.length > 0 ? Math.max(...roomData.map((d) => d.temp)) : 0,
        }
    })

    const chartConfig = {
        temp: {
            label: "Temperature",
            color: "hsl(var(--chart-1))",
        },
    }

    // Forecast für 5 Tage, jeweils um 12:00 Uhr (Mittag) auswählen - IDENTICAL TO BLAZOR
    const getDailyNoonForecast = (forecast: WeatherForecastEntry[]) => {
        // Group by date
        const grouped = forecast.reduce((acc, entry) => {
            const date = new Date(entry.dateTime).toISOString().split("T")[0];
            if (!acc[date]) acc[date] = [];
            acc[date].push(entry);
            return acc;
        }, {} as { [date: string]: WeatherForecastEntry[] });

        // For each day: find entry closest to 12:00, then sort by date
        return Object.entries(grouped)
            .map(([, entries]) => {
                return entries.reduce((prev, curr) => {
                    const prevDiff = Math.abs(new Date(prev.dateTime).getUTCHours() - 12);
                    const currDiff = Math.abs(new Date(curr.dateTime).getUTCHours() - 12);
                    return currDiff < prevDiff ? curr : prev;
                });
            })
            .sort((a, b) => new Date(a.dateTime).getTime() - new Date(b.dateTime).getTime())
            .slice(0, 5);
    };

    // Forecast-Header korrekt berechnen
    const forecastHours = hourlyForecast.length > 1
        ? Math.round((new Date(hourlyForecast[hourlyForecast.length - 1].dateTime).getTime() - new Date(hourlyForecast[0].dateTime).getTime()) / (1000 * 60 * 60))
        : 0;

    return (
        <div className="min-h-screen bg-slate-50 p-4 md:p-6 lg:p-8">
            <div className="max-w-7xl mx-auto space-y-8">
                {/* Header */}
                <div className="text-center space-y-3">
                    <h1 className="text-4xl md:text-5xl font-bold text-slate-900 tracking-tight">Smart Home</h1>
                    <p className="text-lg text-slate-600 font-medium">Temperatur-Monitoring in Echtzeit</p>
                </div>

                {/* Weather Section */}
                <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
                    {/* Current Weather */}
                    <Card
                        className="bg-white border-2 border-slate-200 shadow-lg hover:shadow-xl transition-all duration-300">
                        <CardHeader className="pb-4">
                            <CardTitle className="text-slate-900 flex items-center gap-3 text-xl">
                                <div className="p-2 bg-amber-100 rounded-xl">
                                    {currentWeather && weatherIconMap[currentWeather.icon] ?
                                        React.createElement(weatherIconMap[currentWeather.icon], {className: "h-6 w-6 text-amber-600"}) :
                                        <Sun className="h-6 w-6 text-amber-600"/>}
                                </div>
                                Aktuelles Wetter
                            </CardTitle>
                        </CardHeader>
                        <CardContent className="space-y-6">
                            <div className="flex items-center justify-between">
                                <div className="space-y-2">
                                    <div className="text-4xl font-bold text-slate-900">
                                        {loading ? "Laden..." : currentWeather ? `${currentWeather.temperature.toFixed(1)}°C` : "-"}
                                    </div>
                                    <div className="text-slate-600 font-medium">
                                        {currentWeather ? currentWeather.description : "-"}
                                    </div>
                                </div>
                                <div className="p-4 bg-amber-50 rounded-2xl">
                                    {currentWeather && weatherIconMap[currentWeather.icon] ?
                                        React.createElement(weatherIconMap[currentWeather.icon], {className: "h-12 w-12 text-amber-500"}) :
                                        <Sun className="h-12 w-12 text-amber-500"/>}
                                </div>
                            </div>
                            <div className="flex items-center gap-6 pt-2 border-t border-slate-100">
                                <div className="flex items-center gap-2 text-slate-600">
                                    <Wind className="h-4 w-4"/>
                                    <span
                                        className="font-medium">{currentWeather ? `${currentWeather.windSpeed} m/s` : "-"}</span>
                                </div>
                                <div className="text-slate-600 font-medium">
                                    Luftfeuchtigkeit: {currentWeather ? `${currentWeather.humidity}%` : "-"}
                                </div>
                            </div>

                            {/* Hourly Forecast */}
                            <div className="pt-4 border-t border-slate-100">
                                <h4 className="text-sm font-semibold text-slate-700 mb-3">
                                    Nächste {forecastHours} Stunden
                                </h4>
                                <HourlyForecastTiles forecast={hourlyForecast}/>
                            </div>
                        </CardContent>
                    </Card>

                    {/* 5-Day Forecast */}
                    <Card
                        className="bg-white border-2 border-slate-200 shadow-lg hover:shadow-xl transition-all duration-300">
                        <CardHeader className="pb-4">
                            <CardTitle className="text-slate-900 flex items-center gap-3 text-xl">
                                <div className="p-2 bg-blue-100 rounded-xl">
                                    <Activity className="h-6 w-6 text-blue-600"/>
                                </div>
                                5-Tage Vorhersage
                            </CardTitle>
                        </CardHeader>
                        <CardContent>
                            <div className="space-y-4">
                                {weatherForecast ? getDailyNoonForecast(weatherForecast.forecast).map((entry, index) => {
                                    const Icon = getWeatherIcon(entry.icon);
                                    const day = new Date(entry.dateTime).toLocaleDateString("de-DE", {weekday: "long"});
                                    const entryDate = new Date(entry.dateTime).toISOString().split('T')[0];

                                    return (
                                        <div
                                            key={index}
                                            className="flex items-center justify-between p-3 rounded-xl hover:bg-blue-50 transition-all duration-200 cursor-pointer border border-transparent hover:border-blue-200 hover:shadow-sm group"
                                            onClick={() => {
                                                setSelectedDate(entryDate);
                                                setShowDetailedView(true);
                                            }}
                                        >
                                            <div className="flex items-center gap-4">
                                                <div
                                                    className="p-2 bg-slate-100 rounded-lg group-hover:bg-blue-100 transition-colors">
                                                    <Icon className="h-5 w-5 text-blue-500"/>
                                                </div>
                                                <div>
                                                    <div
                                                        className="font-semibold text-slate-900 group-hover:text-blue-900 transition-colors">
                                                        {index === 0 ? "Heute" : day}
                                                    </div>
                                                    <div
                                                        className="text-sm text-slate-600 group-hover:text-blue-700 transition-colors">
                                                        {entry.description}
                                                    </div>
                                                </div>
                                            </div>
                                            <div className="text-right">
                                                <div
                                                    className="text-xl font-bold text-slate-900 group-hover:text-blue-900 transition-colors">
                                                    {entry.temperature.toFixed(1)}°C
                                                </div>
                                                <div
                                                    className="text-xs text-slate-500 group-hover:text-blue-600 transition-colors">
                                                    Klicken für Details
                                                </div>
                                            </div>
                                        </div>
                                    );
                                }) : <div>Laden...</div>}
                            </div>
                        </CardContent>
                    </Card>
                </div>

                {/* Room Temperature Charts */}
                <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
                    {rooms.map((room, index) => (
                        <Card
                            key={room.name}
                            className={`bg-white border-2 ${room.borderColor} shadow-lg hover:shadow-xl transition-all duration-300 overflow-hidden`}
                        >
                            <CardHeader className="pb-4">
                                <CardTitle className="flex items-center justify-between">
                                    <div className="flex items-center gap-3">
                                        <div className={`p-3 ${room.lightColor} rounded-xl`}>
                                            <room.icon className={`h-6 w-6 ${room.textColor}`}/>
                                        </div>
                                        <div>
                                            <h3 className="text-xl font-bold text-slate-900">{room.name}</h3>
                                            <p className="text-sm text-slate-600">Raumtemperatur</p>
                                        </div>
                                    </div>
                                    <div className="text-right">
                                        <div className="text-3xl font-bold text-slate-900">{room.current.toFixed(1)}°C
                                        </div>
                                        <div className="text-sm text-slate-600 font-medium">Aktuell</div>
                                    </div>
                                </CardTitle>
                            </CardHeader>
                            <CardContent className="space-y-6">
                                <div className="h-48">
                                    <ChartContainer config={chartConfig} className="h-full w-full">
                                        <AreaChart width={478} height={192} data={room.data}
                                                   margin={{top: 10, right: 10, left: 10, bottom: 10}}>
                                            <defs>
                                                <linearGradient id={`area-${index}`} x1="0" y1="0" x2="0" y2="1">
                                                    <stop offset="5%" stopColor={room.chartColor} stopOpacity={0.2}/>
                                                    <stop offset="95%" stopColor={room.chartColor} stopOpacity={0.05}/>
                                                </linearGradient>
                                            </defs>
                                            <CartesianGrid
                                                strokeDasharray="3 3"
                                                vertical={false}
                                                stroke="#e2e8f0"
                                                strokeOpacity={0.5}
                                            />
                                            <XAxis dataKey="hour" axisLine={false} tickLine={false} tick={false}/>
                                            <YAxis
                                                axisLine={false}
                                                tickLine={false}
                                                tick={{fontSize: 12, fill: "#64748b", fontWeight: 500}}
                                                domain={["dataMin - 1", "dataMax + 1"]}
                                                tickFormatter={(value) => `${value}°`}
                                            />
                                            <ChartTooltip
                                                content={<ChartTooltipContent/>}
                                                labelFormatter={(value) => `${value}:00 Uhr`}
                                                formatter={(value) => [`${value}°C`, "Temperatur"]}
                                            />
                                            <Area
                                                type="monotone"
                                                dataKey="temp"
                                                stroke={room.chartColor}
                                                strokeWidth={3}
                                                fill={`url(#area-${index})`}
                                                dot={false}
                                                activeDot={{
                                                    r: 6,
                                                    stroke: room.chartColor,
                                                    strokeWidth: 2,
                                                    fill: "white",
                                                }}
                                            />
                                        </AreaChart>
                                    </ChartContainer>
                                </div>

                                <div className="grid grid-cols-3 gap-4">
                                    <div className="text-center p-3 bg-slate-50 rounded-xl">
                                        <div className="text-lg font-bold text-blue-600">{room.min.toFixed(1)}°C</div>
                                        <div className="text-sm text-slate-600 font-medium">Minimum</div>
                                    </div>
                                    <div className="text-center p-3 bg-slate-50 rounded-xl">
                                        <div className="text-lg font-bold text-red-600">{room.max.toFixed(1)}°C</div>
                                        <div className="text-sm text-slate-600 font-medium">Maximum</div>
                                    </div>
                                    <div className="text-center p-3 bg-slate-50 rounded-xl">
                                        <div className="text-lg font-bold text-emerald-600">
                                            {(room.data.reduce((sum, d) => sum + d.temp, 0) / room.data.length).toFixed(1)}°C
                                        </div>
                                        <div className="text-sm text-slate-600 font-medium">Durchschnitt</div>
                                    </div>
                                </div>
                            </CardContent>
                        </Card>
                    ))}
                </div>

                {/* System Status */}
                <Card className="bg-white border-2 border-slate-200 shadow-lg">
                    <CardHeader>
                        <CardTitle className="text-slate-900 flex items-center gap-3 text-xl">
                            <div className="p-2 bg-green-100 rounded-xl">
                                <Activity className="h-6 w-6 text-green-600"/>
                            </div>
                            System Status
                        </CardTitle>
                    </CardHeader>
                    <CardContent>
                        <div className="grid grid-cols-2 md:grid-cols-4 gap-6">
                            <div className="text-center p-4 bg-green-50 rounded-xl border border-green-200">
                                <div className="text-2xl font-bold text-green-600 mb-1">Online</div>
                                <div className="text-sm text-slate-600 font-medium">Alle Sensoren</div>
                            </div>
                            <div className="text-center p-4 bg-blue-50 rounded-xl border border-blue-200">
                                <div className="text-2xl font-bold text-blue-600 mb-1">
                                    {rooms.length > 0 ? (rooms.reduce((sum, room) => sum + room.current, 0) / rooms.length).toFixed(1) : "21.5"}°C
                                </div>
                                <div className="text-sm text-slate-600 font-medium">Haus-Durchschnitt</div>
                            </div>
                            <div className="text-center p-4 bg-amber-50 rounded-xl border border-amber-200">
                                <div className="text-2xl font-bold text-amber-600 mb-1">65%</div>
                                <div className="text-sm text-slate-600 font-medium">Energieeffizienz</div>
                            </div>
                            <div className="text-center p-4 bg-violet-50 rounded-xl border border-violet-200">
                                <div className="text-2xl font-bold text-violet-600 mb-1">Auto</div>
                                <div className="text-sm text-slate-600 font-medium">Heizmodus</div>
                            </div>
                        </div>
                    </CardContent>
                </Card>

                {/* Detailed Day View Modal */}
                {showDetailedView && (
                    <DetailedDayView
                        date={selectedDate}
                        forecast={weatherForecast}
                        onClose={() => {
                            setShowDetailedView(false);
                            setSelectedDate(null);
                        }}
                    />
                )}
            </div>
        </div>
    )
}
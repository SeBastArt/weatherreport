# Testing Guide for Temperature Dashboard

This document outlines the testing setup and best practices for the temperature-dashboard Next.js application.

## Test Framework Setup

The project uses the following testing stack:

- **Jest**: Test runner and assertion library
- **React Testing Library**: Testing utilities for React components
- **@testing-library/jest-dom**: Custom Jest matchers for DOM elements
- **@testing-library/user-event**: User interaction simulation

## Configuration Files

### `jest.config.js`

- Configures Next.js integration with Jest
- Sets up module aliases and path mapping
- Configures coverage collection and reporting
- Sets test environment to jsdom for DOM testing

### `jest.setup.js`

- Imports testing library extensions
- Mocks Next.js router
- Sets up global fetch mocks
- Configures environment variables

## Test Structure

```
src/
├── components/
│   └── __tests__/
│       └── smart-home-temperature.test.tsx
├── __tests__/
│   └── utils.test.ts
└── ...

__tests__/
└── api.test.ts
```

## Running Tests

```bash
# Run all tests
npm test

# Run tests in watch mode
npm run test:watch

# Run tests with coverage
npm run test:coverage
```

## Testing Best Practices

### 1. Test Organization

- **Unit Tests**: Test individual functions and utilities in `src/__tests__/`
- **Component Tests**: Test React components in `src/components/__tests__/`
- **Integration Tests**: Test API interactions in `__tests__/`

### 2. Test Data Management

Use factory functions for creating test data:

```typescript
const createMockCurrentWeather = (overrides = {}) => ({
  city: 'Dresden',
  temperature: 22.5,
  // ... other properties
  ...overrides
})
```

### 3. Mocking Strategy

- **External Libraries**: Mock Recharts, UI components
- **API Calls**: Mock fetch responses with realistic data
- **Environment**: Mock Next.js router and environment variables

### 4. Assertions

Use specific, meaningful assertions:

```typescript
// Good: Specific and descriptive
expect(screen.getByText('22.5°C')).toBeInTheDocument()
expect(screen.getByRole('button', { name: 'Klicken für Details' })).toBeEnabled()

// Avoid: Vague or brittle assertions  
expect(screen.getAllByText(/°C/)).toHaveLength.greaterThan(0)
```

### 5. Async Testing

Always use proper async handling:

```typescript
await waitFor(() => {
  expect(screen.getByText('24.1°C')).toBeInTheDocument()
}, { timeout: 3000 })
```

### 6. Cleanup

Use proper setup/teardown:

```typescript
beforeEach(() => {
  // Setup mocks
})

afterEach(() => {
  cleanup()
  jest.clearAllMocks()
})
```

## Test Categories

### Component Tests (`simple.test.tsx`, `weather-utils.test.ts`)

Tests basic functionality and weather utilities:

- ✅ Simple component rendering
- ✅ Environment setup validation
- ✅ Temperature calculations (min, max, average)
- ✅ UTC time handling and parsing
- ✅ Weather icon mapping
- ✅ Data validation functions

### API Integration Tests (`api.test.ts`)

Tests backend API interactions:

- ✅ Weather endpoint responses
- ✅ IoT sensor data endpoints
- ✅ Error handling for different HTTP status codes
- ✅ Network error scenarios

## Coverage Goals

Maintain minimum coverage thresholds:

- **Statements**: 80%
- **Branches**: 75%
- **Functions**: 80%
- **Lines**: 80%

## Common Testing Patterns

### Testing Modal Interactions

```typescript
it('opens detailed day view when forecast item is clicked', async () => {
  const user = userEvent.setup()
  render(<SmartHomeTemperature />)
  
  await waitFor(() => {
    expect(screen.getByText('24.1°C')).toBeInTheDocument()
  })

  const detailsButton = screen.getByText('Klicken für Details')
  await user.click(detailsButton)

  await waitFor(() => {
    expect(screen.getByText('Wettervorhersage im Tagesverlauf')).toBeInTheDocument()
  })
})
```

### Testing Error States

```typescript
it('handles API errors gracefully', async () => {
  (global.fetch as jest.Mock).mockImplementation(() => 
    Promise.resolve({
      ok: false,
      status: 500,
      statusText: 'Internal Server Error'
    })
  )

  expect(() => render(<SmartHomeTemperature />)).not.toThrow()
  expect(screen.getByText('Smart Home')).toBeInTheDocument()
})
```

### Testing Environment Configuration

```typescript
it('should throw error if backend URL is not configured', () => {
  const originalEnv = process.env.NEXT_PUBLIC_BACKEND_API_URL
  delete process.env.NEXT_PUBLIC_BACKEND_API_URL
  
  expect(() => render(<SmartHomeTemperature />)).toThrow(
    'NEXT_PUBLIC_BACKEND_API_URL environment variable is required!'
  )
  
  process.env.NEXT_PUBLIC_BACKEND_API_URL = originalEnv
})
```

## Debugging Tests

### Common Issues

1. **Timing Issues**: Use `waitFor` with appropriate timeouts
2. **Mock Issues**: Ensure mocks are properly reset between tests
3. **DOM Issues**: Use `cleanup()` after each test
4. **Async Issues**: Always await async operations

### Debug Commands

```bash
# Run specific test file
npm test smart-home-temperature.test.tsx

# Run tests with verbose output
npm test -- --verbose

# Run tests in debug mode
npm test -- --runInBand --no-cache
```

## Adding New Tests

1. **Create test file** in appropriate `__tests__` directory
2. **Follow naming convention**: `component-name.test.tsx`
3. **Use descriptive test names** that explain what is being tested
4. **Group related tests** using `describe` blocks
5. **Add appropriate mocks** for external dependencies
6. **Include edge cases** and error scenarios
7. **Update coverage thresholds** if needed

This testing setup ensures comprehensive coverage of the temperature dashboard functionality while following React
Testing Library best practices for maintainable, reliable tests.
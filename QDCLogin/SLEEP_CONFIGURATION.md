# Sleep Configuration for Test Automation

This document explains how to configure sleep timing in the QDC Test Automation Framework.

## Overview

The test automation framework now supports configurable sleep timing that allows you to:
- Enable or disable all `Thread.Sleep` calls in tests
- Configure the default sleep duration
- Override sleep duration for specific operations

## Configuration Options

### Environment Variables

Add these variables to your `.env` file:

```env
# Sleep Configuration
ENABLE_SLEEP=true          # Set to false to disable all sleep calls
SLEEP_DURATION=2000        # Default sleep duration in milliseconds
```

### Configuration Values

| Variable | Default | Description |
|----------|---------|-------------|
| `ENABLE_SLEEP` | `true` | When `true`, sleep calls are executed. When `false`, no sleep occurs. |
| `SLEEP_DURATION` | `2000` | Default sleep duration in milliseconds (2 seconds) |

## Usage Examples

### 1. Using Default Sleep Duration

```csharp
// This will sleep for the duration specified in SLEEP_DURATION (default: 2000ms)
SharedContext.ConditionalSleep();
```

### 2. Using Custom Sleep Duration

```csharp
// This will sleep for 3000ms regardless of SLEEP_DURATION setting
SharedContext.ConditionalSleep(3000);
```

### 3. Disabling Sleep Completely

Set in your `.env` file:
```env
ENABLE_SLEEP=false
```

Now all `SharedContext.ConditionalSleep()` calls will be ignored.

## Migration Guide

### Before (Hard-coded sleep)
```csharp
Thread.Sleep(2000);
```

### After (Configurable sleep)
```csharp
SharedContext.ConditionalSleep(2000);
```

## Benefits

1. **Flexible Testing**: Run tests with or without sleep timing
2. **Faster Execution**: Disable sleep for faster test runs
3. **Debugging**: Enable sleep to see test execution step-by-step
4. **Environment Specific**: Different sleep settings for different environments

## Use Cases

### Development/CI Environment
```env
ENABLE_SLEEP=false
SLEEP_DURATION=0
```
- Faster test execution
- No visual delays

### Debug/Manual Testing
```env
ENABLE_SLEEP=true
SLEEP_DURATION=3000
```
- Slower execution for debugging
- Visual confirmation of each step

### Production Testing
```env
ENABLE_SLEEP=true
SLEEP_DURATION=2000
```
- Balanced speed and reliability
- Standard timing for UI interactions

## Implementation Details

The conditional sleep functionality is implemented in:
- `TestConfiguration.cs`: Configuration methods and conditional sleep logic
- `SharedContext.cs`: Helper method for step definitions
- Step definition files: Replace `Thread.Sleep()` with `SharedContext.ConditionalSleep()`

## Running Tests with Different Sleep Configurations

### Run with sleep enabled (default)
```bash
dotnet test
```

### Run with sleep disabled
```bash
# Set environment variable before running
$env:ENABLE_SLEEP="false"
dotnet test
```

### Run with custom sleep duration
```bash
# Set environment variable before running
$env:SLEEP_DURATION="1000"
dotnet test
```

## Troubleshooting

### Tests running too fast
- Set `ENABLE_SLEEP=true` in your `.env` file
- Increase `SLEEP_DURATION` value

### Tests running too slow
- Set `ENABLE_SLEEP=false` to disable all sleep
- Or decrease `SLEEP_DURATION` value

### Sleep not working
- Check that your `.env` file is in the correct location
- Verify environment variable names are correct
- Ensure the `.env` file is being loaded properly

## Best Practices

1. **Use explicit waits when possible**: Prefer WebDriverWait over Thread.Sleep
2. **Use conditional sleep for UI stability**: Only use sleep when necessary for UI interactions
3. **Configure per environment**: Use different settings for development, testing, and production
4. **Document sleep requirements**: Add comments explaining why sleep is needed in specific scenarios 
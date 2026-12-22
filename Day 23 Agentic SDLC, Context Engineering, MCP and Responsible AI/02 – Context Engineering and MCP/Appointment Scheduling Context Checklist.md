# Appointment Scheduling Context Checklist

## Required context

- Doctor identity and speciality.
- Available dates and times, including timezone.
- Appointment duration and existing bookings.
- Patient preference for date, time, clinician and location.
- Telehealth or in-person format where applicable.
- Emergency-slot rules and whether emergency demand can override standard booking.
- Waiting-list or cancellation-policy rules.
- Patient identity and authorization for viewing or changing a booking.
- Privacy and minimum necessary information rules.
- Expected answer format, including proposed slots and confirmation state.
- Current date and timezone to prevent stale or past scheduling.

## Context quality for rescheduling

A poor context set may miss the original appointment, timezone, cancellation deadline, replacement preference or emergency override. The assistant should not guess an available slot. It should request the missing field or return a constrained, explainable result.

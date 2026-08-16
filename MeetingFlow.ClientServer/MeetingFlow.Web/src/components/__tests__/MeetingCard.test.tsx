import { render, screen } from '@testing-library/react';
import { MemoryRouter } from 'react-router-dom';
import { describe, expect, it } from 'vitest';
import type { Meeting } from '../../types/models';
import MeetingCard from '../MeetingCard';

const meeting: Meeting = {
  id: '1',
  title: 'Test meeting',
  description: 'Test description',
  status: 'Published',
  startsAt: '2026-01-01',
  endsAt: '2026-01-01',
  createdAt: '2025-12-01',
  venueId: '1',
  sessions: [],
  registrations: [],
  feedback: [],
};

describe('MeetingCard', () => {
  it.each([
    ['Published', 'badge-published'],
    ['Draft', 'badge-draft'],
    ['Cancelled', 'badge-cancelled'],
  ])('shows the %s badge', (status, badgeClass) => {
    render(
      <MemoryRouter>
        <MeetingCard meeting={{ ...meeting, status }} />
      </MemoryRouter>,
    );

    expect(screen.getByText(status)).toHaveClass(badgeClass);
  });
});

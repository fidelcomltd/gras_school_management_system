import { MemoryRouter, Route, Routes } from 'react-router';
import { describe, expect, it } from 'vitest';
import { mockMe } from '@/test/mock-me';
import { renderWithProviders, screen, waitFor, within } from '@/test/render';
import { apiUrl, http, HttpResponse } from '@/test/msw/handlers';
import { server } from '@/test/msw/server';
import { PupilDetailScreen } from './pupil-detail-screen';
import { pupil } from './test-fixtures';

const BLOCKING = [
  { step: 3, code: 'contacts.responsible_adult', message: 'Add the father, mother or guardian.' },
  { step: 5, code: 'health.unanswered', message: 'Answer all three health questions: allergy, medical condition, medication.' },
];

function mockPendingPupil() {
  server.use(
    http.get(apiUrl('/api/v1/pupils/:id'), () => HttpResponse.json(pupil())),
    http.get(apiUrl('/api/v1/admissions/:id/completeness'), () =>
      HttpResponse.json({ pupilId: 'pupil-1', blocking: BLOCKING, chased: [], chasedPercent: 40 }),
    ),
    http.get(apiUrl('/api/v1/pupils/:pupilId/contacts'), () => HttpResponse.json({ pupilId: 'pupil-1', items: [] })),
    http.get(apiUrl('/api/v1/pupils/:pupilId/health'), () =>
      HttpResponse.json({
        pupilId: 'pupil-1', hasAllergy: null, allergyDetails: null, hasMedicalCondition: null, medicalConditionDetails: null,
        takesRegularMedication: null, medicationDetails: null, specialInstructions: null, preferredHospital: null, hospitalPhone: null,
        bloodGroup: null, genotype: null,
      }),
    ),
  );
}

function renderScreen() {
  return renderWithProviders(
    <MemoryRouter initialEntries={['/pupils/pupil-1']}>
      <Routes>
        <Route path="/pupils/:id" element={<PupilDetailScreen />} />
      </Routes>
    </MemoryRouter>,
  );
}

describe('PupilDetailScreen admission sections', () => {
  it('lists what blocks approval, and Go opens the step that fixes it', async () => {
    mockMe('pupil.view', 'contact.view', 'contact.update', 'pupil.safeguarding.view', 'pupil.safeguarding.update');
    mockPendingPupil();

    const { user } = renderScreen();
    expect(await screen.findByText('Before this admission can be approved')).toBeInTheDocument();
    expect(screen.getByText('Add the father, mother or guardian.')).toBeInTheDocument();

    await user.click(screen.getAllByRole('button', { name: 'Go' })[1] as HTMLElement);

    expect(await screen.findByRole('tab', { name: 'Health', selected: true })).toBeInTheDocument();
    expect(await screen.findByText('Does the child have any allergy?')).toBeInTheDocument();
    expect(screen.getAllByText('Not answered yet')).toHaveLength(3);
  });

  it('saves contacts with the first parent as primary, and copies the father into the emergency slot', async () => {
    mockMe('pupil.view', 'contact.view', 'contact.update');
    mockPendingPupil();
    let saved: { contacts: { role: string; fullName: string; phone: string; relationship: string | null; isPrimaryContact: boolean }[] } | undefined;
    server.use(
      http.put(apiUrl('/api/v1/pupils/:pupilId/contacts'), async ({ request }) => {
        saved = (await request.json()) as typeof saved;
        return HttpResponse.json({ pupilId: 'pupil-1', items: [] });
      }),
    );

    const { user } = renderScreen();
    await user.click(await screen.findByRole('tab', { name: 'Contacts' }));
    await user.type(await screen.findByLabelText('Father: full name'), 'Emeka Okafor');
    await user.type(screen.getByLabelText('Father: phone'), '08031234567');
    const emergency = screen.getByRole('group', { name: 'Primary emergency contact' });
    expect(within(emergency).queryByRole('button', { name: 'Copy from guardian' })).not.toBeInTheDocument();
    await user.click(within(emergency).getByRole('button', { name: 'Copy from father' }));
    await user.click(screen.getByRole('button', { name: 'Save contacts' }));

    await waitFor(() => expect(saved?.contacts).toHaveLength(2));
    expect(saved?.contacts[0]).toMatchObject({ role: 'Father', fullName: 'Emeka Okafor', phone: '08031234567', isPrimaryContact: true });
    expect(saved?.contacts[1]).toMatchObject({ role: 'EmergencyPrimary', fullName: 'Emeka Okafor', relationship: 'Father', isPrimaryContact: false });
  });

  it("copies the guardian into the alternative emergency slot with the guardian's own relationship", async () => {
    mockMe('pupil.view', 'contact.view', 'contact.update');
    mockPendingPupil();
    let saved: { contacts: { role: string; fullName: string; phone: string; relationship: string | null }[] } | undefined;
    server.use(
      http.put(apiUrl('/api/v1/pupils/:pupilId/contacts'), async ({ request }) => {
        saved = (await request.json()) as typeof saved;
        return HttpResponse.json({ pupilId: 'pupil-1', items: [] });
      }),
    );

    const { user } = renderScreen();
    await user.click(await screen.findByRole('tab', { name: 'Contacts' }));
    await user.type(await screen.findByLabelText('Guardian (if applicable): full name'), 'Ngozi Eze');
    await user.type(screen.getByLabelText('Guardian (if applicable): relationship to the pupil'), 'Aunt');
    await user.type(screen.getByLabelText('Guardian (if applicable): phone'), '08031234567');
    await user.click(within(screen.getByRole('group', { name: 'Alternative emergency contact (optional)' })).getByRole('button', { name: 'Copy from guardian' }));
    await user.click(screen.getByRole('button', { name: 'Save contacts' }));

    await waitFor(() => expect(saved?.contacts).toHaveLength(2));
    expect(saved?.contacts[1]).toMatchObject({ role: 'EmergencyAlternate', fullName: 'Ngozi Eze', phone: '08031234567', relationship: 'Aunt' });
  });

  it('saves an alternative emergency contact with a name alone, sending no phone or relationship', async () => {
    mockMe('pupil.view', 'contact.view', 'contact.update');
    mockPendingPupil();
    let saved: { contacts: { role: string; phone: string | null; relationship: string | null }[] } | undefined;
    server.use(
      http.put(apiUrl('/api/v1/pupils/:pupilId/contacts'), async ({ request }) => {
        saved = (await request.json()) as typeof saved;
        return HttpResponse.json({ pupilId: 'pupil-1', items: [] });
      }),
    );

    const { user } = renderScreen();
    await user.click(await screen.findByRole('tab', { name: 'Contacts' }));
    expect(await screen.findByLabelText('Father: WhatsApp (optional)')).toBeInTheDocument();
    await user.type(screen.getByLabelText('Alternative emergency contact: full name'), 'Ngozi Eze');
    await user.click(screen.getByRole('button', { name: 'Save contacts' }));

    await waitFor(() => expect(saved?.contacts).toHaveLength(1));
    expect(saved?.contacts[0]).toMatchObject({ role: 'EmergencyAlternate', phone: null, relationship: null });
  });

  it('uploads a photograph for a barred person and attaches it when the answer is saved', async () => {
    mockMe('pupil.view', 'contact.view', 'pupil.safeguarding.view', 'pupil.safeguarding.update');
    mockPendingPupil();
    let saved: { hasBarredPersons: boolean; persons: { fullName: string; photoId: string | null }[] } | undefined;
    server.use(
      http.get(apiUrl('/api/v1/pupils/:pupilId/pickup-persons'), () => HttpResponse.json({ pupilId: 'pupil-1', items: [] })),
      http.get(apiUrl('/api/v1/pupils/:pupilId/barred-persons'), () => HttpResponse.json({ pupilId: 'pupil-1', hasBarredPersons: null, items: [] })),
      http.post(apiUrl('/api/v1/pupils/:pupilId/barred-persons/photos'), () => HttpResponse.json({ photoId: 'photo-1' })),
      http.put(apiUrl('/api/v1/pupils/:pupilId/barred-persons'), async ({ request }) => {
        saved = (await request.json()) as typeof saved;
        return HttpResponse.json({ pupilId: 'pupil-1', hasBarredPersons: true, items: [] });
      }),
    );

    const { user } = renderScreen();
    await user.click(await screen.findByRole('tab', { name: 'Collection' }));
    await user.click(await screen.findByRole('radio', { name: 'Yes' }));
    await user.type(screen.getByLabelText('Barred person 1: name'), 'John Doe');
    await user.upload(screen.getByLabelText('Barred person 1: photograph'), new File(['jpeg'], 'john.jpg', { type: 'image/jpeg' }));
    expect(await screen.findByRole('img', { name: 'Photograph of barred person 1' })).toBeInTheDocument();
    await user.click(screen.getByRole('button', { name: 'Save answer' }));

    await waitFor(() => expect(saved?.persons).toEqual([{ fullName: 'John Doe', details: null, photoId: 'photo-1' }]));
  });

  it("shows a rejected contact's own reason, not the generic validation message", async () => {
    mockMe('pupil.view', 'contact.view', 'contact.update');
    mockPendingPupil();
    server.use(
      http.put(apiUrl('/api/v1/pupils/:pupilId/contacts'), () =>
        HttpResponse.json(
          {
            type: 'about:blank', title: 'One or more validation errors occurred.', status: 422, errorCode: 'validation', traceId: 't',
            errors: { 'Contacts[0]': ['Enter a Nigerian phone number, for example 08031234567.'] },
          },
          { status: 422, headers: { 'Content-Type': 'application/problem+json' } },
        ),
      ),
    );

    const { user } = renderScreen();
    await user.click(await screen.findByRole('tab', { name: 'Contacts' }));
    await user.type(await screen.findByLabelText('Father: full name'), 'Emeka Okafor');
    await user.type(screen.getByLabelText('Father: phone'), '0803');
    await user.click(screen.getByRole('button', { name: 'Save contacts' }));

    expect(await screen.findByText('Enter a Nigerian phone number, for example 08031234567.')).toBeInTheDocument();
  });

  it('clears a blood group back to blank with Not known, since both are optional', async () => {
    mockMe('pupil.view', 'pupil.safeguarding.view', 'pupil.safeguarding.update');
    mockPendingPupil();
    let saved: { bloodGroup: string | null; genotype: string | null } | undefined;
    server.use(
      http.get(apiUrl('/api/v1/pupils/:pupilId/health'), () =>
        HttpResponse.json({
          pupilId: 'pupil-1', hasAllergy: false, allergyDetails: null, hasMedicalCondition: false, medicalConditionDetails: null,
          takesRegularMedication: false, medicationDetails: null, specialInstructions: null, preferredHospital: null, hospitalPhone: null,
          bloodGroup: 'OPositive', genotype: 'AS',
        }),
      ),
      http.put(apiUrl('/api/v1/pupils/:pupilId/health'), async ({ request }) => {
        saved = (await request.json()) as typeof saved;
        return HttpResponse.json({});
      }),
    );

    const { user } = renderScreen();
    await user.click(await screen.findByRole('tab', { name: 'Health' }));
    await user.click(await screen.findByRole('combobox', { name: 'Blood group' }));
    await user.click(await screen.findByRole('option', { name: 'Not known' }));
    await user.click(screen.getByRole('button', { name: 'Save health' }));

    await waitFor(() => expect(saved).toBeDefined());
    expect(saved).toMatchObject({ bloodGroup: null, genotype: 'AS' });
  });

  it('hides the Health tab from staff without the safeguarding privilege', async () => {
    mockMe('pupil.view', 'contact.view');
    mockPendingPupil();

    renderScreen();
    expect(await screen.findByRole('tab', { name: 'Contacts' })).toBeInTheDocument();
    expect(screen.queryByRole('tab', { name: 'Health' })).not.toBeInTheDocument();
  });
});

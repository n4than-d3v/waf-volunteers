import { createAction, props } from '@ngrx/store';
import {
  AdmitPatientCommand,
  FirstTimePatientAdmissions,
  FirstTimeReceptionPayments,
  RecentPeopleResults,
  ReceptionDashboard,
  SearchPeopleResults,
  TakePaymentCommand,
} from './state';

export const getReceptionDashboard = createAction('[Reception] Get dashboard');
export const getReceptionDashboardSuccess = createAction(
  '[Reception] Get dashboard: Success',
  props<{ dashboard: ReceptionDashboard }>(),
);
export const getReceptionDashboardFailure = createAction(
  '[Reception] Get dashboard: Failure',
);

export const searchPeople = createAction(
  '[Reception] Search people',
  props<{ text: string }>(),
);
export const searchPeopleSuccess = createAction(
  '[Reception] Search people: Success',
  props<{ results: SearchPeopleResults }>(),
);
export const searchPeopleFailure = createAction(
  '[Reception] Search people: Failure',
);

export const getMostRecentPeople = createAction(
  '[Reception] Get most recent people',
);
export const getMostRecentPeopleSuccess = createAction(
  '[Reception] Get most recent people: Success',
  props<{ results: RecentPeopleResults }>(),
);
export const getMostRecentPeopleFailure = createAction(
  '[Reception] Get most recent people: Failure',
);

export const getMerchandise = createAction('[Reception] Get merchandise');
export const getMerchandiseSuccess = createAction(
  '[Reception] Get merchandise: Success',
  props<{ merchandise: any[] }>(),
);
export const getMerchandiseFailure = createAction(
  '[Reception] Get merchandise: Failure',
);

export const getFirstTimePatientAdmissions = createAction(
  '[Reception] Get first time patient admissions',
);
export const getFirstTimePatientAdmissionsSuccess = createAction(
  '[Reception] Get first time patient admissions: Success',
  props<{ admissions: FirstTimePatientAdmissions }>(),
);
export const getFirstTimePatientAdmissionsFailure = createAction(
  '[Reception] Get first time patient admissions: Failure',
);

export const getFirstTimeReceptionPayments = createAction(
  '[Reception] Get first time reception payments',
);
export const getFirstTimeReceptionPaymentsSuccess = createAction(
  '[Reception] Get first time reception payments: Success',
  props<{ payments: FirstTimeReceptionPayments }>(),
);
export const getFirstTimeReceptionPaymentsFailure = createAction(
  '[Reception] Get first time reception payments: Failure',
);

export const admitPatient = createAction(
  '[Reception] Admit patient',
  props<{ admission: AdmitPatientCommand }>(),
);
export const admitPatientSuccess = createAction(
  '[Reception] Admit patient: Success',
);
export const admitPatientFailure = createAction(
  '[Reception] Admit patient: Failure',
);

export const takePayment = createAction(
  '[Reception] Take payment',
  props<{ payment: TakePaymentCommand }>(),
);
export const takePaymentSuccess = createAction(
  '[Reception] Take payment: Success',
);
export const takePaymentFailure = createAction(
  '[Reception] Take payment: Failure',
);

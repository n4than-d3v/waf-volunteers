import { createFeatureSelector, createSelector } from '@ngrx/store';
import { ReceptionState } from './state';

export const selectReceptionState =
  createFeatureSelector<ReceptionState>('reception');

export const selectReceptionDashboard = createSelector(
  selectReceptionState,
  (state) => state.dashboard,
);

export const selectReceptionSearchPeopleResults = createSelector(
  selectReceptionState,
  (state) => state.searchPeopleResults,
);

export const selectReceptionFirstTimeAdmissions = createSelector(
  selectReceptionState,
  (state) => state.firstTimeAdmissions,
);

export const selectReceptionFirstTimePayments = createSelector(
  selectReceptionState,
  (state) => state.firstTimePayments,
);

export const selectReceptionAdmission = createSelector(
  selectReceptionState,
  (state) => state.admission,
);

export const selectReceptionPayment = createSelector(
  selectReceptionState,
  (state) => state.payment,
);

export const selectReceptionRecentPeopleResults = createSelector(
  selectReceptionState,
  (state) => state.recentPeopleResults,
);

export const selectReceptionMerchandise = createSelector(
  selectReceptionState,
  (state) => state.merchandise,
);

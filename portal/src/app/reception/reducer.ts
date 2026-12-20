import { createReducer, on } from '@ngrx/store';
import { ReceptionState, initialReceptionState } from './state';
import {
  admitPatient,
  admitPatientFailure,
  admitPatientSuccess,
  getFirstTimePatientAdmissions,
  getFirstTimePatientAdmissionsFailure,
  getFirstTimePatientAdmissionsSuccess,
  getFirstTimeReceptionPayments,
  getFirstTimeReceptionPaymentsFailure,
  getFirstTimeReceptionPaymentsSuccess,
  getMerchandise,
  getMerchandiseFailure,
  getMerchandiseSuccess,
  getMostRecentPeople,
  getMostRecentPeopleFailure,
  getMostRecentPeopleSuccess,
  getReceptionDashboard,
  getReceptionDashboardFailure,
  getReceptionDashboardSuccess,
  searchPeople,
  searchPeopleFailure,
  searchPeopleSuccess,
  takePayment,
  takePaymentFailure,
  takePaymentSuccess,
} from './actions';

export const receptionReducer = createReducer<ReceptionState>(
  initialReceptionState,
  on(getReceptionDashboard, (state) => ({
    ...state,
    dashboard: {
      data: null,
      loading: true,
      success: false,
      error: false,
    },
  })),
  on(getReceptionDashboardSuccess, (state, { dashboard }) => {
    return {
      ...state,
      dashboard: {
        data: dashboard,
        loading: false,
        success: true,
        error: false,
      },
    };
  }),
  on(getReceptionDashboardFailure, (state, _) => ({
    ...state,
    dashboard: {
      data: null,
      loading: false,
      success: false,
      error: true,
    },
  })),
  on(getFirstTimePatientAdmissions, (state) => ({
    ...state,
    firstTimeAdmissions: {
      ...state.firstTimeAdmissions,
      loading: true,
      success: false,
      error: false,
    },
  })),
  on(getFirstTimePatientAdmissionsSuccess, (state, { admissions }) => {
    return {
      ...state,
      firstTimeAdmissions: {
        data: admissions,
        loading: false,
        success: true,
        error: false,
      },
    };
  }),
  on(getFirstTimePatientAdmissionsFailure, (state, _) => ({
    ...state,
    firstTimeAdmissions: {
      data: null,
      loading: false,
      success: false,
      error: true,
    },
  })),
  on(getFirstTimeReceptionPayments, (state) => ({
    ...state,
    firstTimePayments: {
      ...state.firstTimePayments,
      loading: true,
      success: false,
      error: false,
    },
  })),
  on(getFirstTimeReceptionPaymentsSuccess, (state, { payments }) => {
    return {
      ...state,
      firstTimePayments: {
        data: payments,
        loading: false,
        success: true,
        error: false,
      },
    };
  }),
  on(getFirstTimeReceptionPaymentsFailure, (state, _) => ({
    ...state,
    firstTimePayments: {
      data: null,
      loading: false,
      success: false,
      error: true,
    },
  })),
  on(searchPeople, (state) => ({
    ...state,
    searchPeopleResults: {
      data: null,
      loading: true,
      success: false,
      error: false,
    },
  })),
  on(searchPeopleSuccess, (state, { results }) => {
    return {
      ...state,
      searchPeopleResults: {
        data: results,
        loading: false,
        success: true,
        error: false,
      },
    };
  }),
  on(searchPeopleFailure, (state, _) => ({
    ...state,
    searchPeopleResults: {
      data: null,
      loading: false,
      success: false,
      error: true,
    },
  })),
  on(getMostRecentPeople, (state) => ({
    ...state,
    recentPeopleResults: {
      data: null,
      loading: true,
      success: false,
      error: false,
    },
  })),
  on(getMostRecentPeopleSuccess, (state, { results }) => {
    return {
      ...state,
      recentPeopleResults: {
        data: results,
        loading: false,
        success: true,
        error: false,
      },
    };
  }),
  on(getMostRecentPeopleFailure, (state, _) => ({
    ...state,
    recentPeopleResults: {
      data: null,
      loading: false,
      success: false,
      error: true,
    },
  })),
  on(admitPatient, (state, { admission }) => ({
    ...state,
    admission: {
      data: admission,
      loading: true,
      success: false,
      error: false,
    },
  })),
  on(admitPatientSuccess, (state) => ({
    ...state,
    admission: {
      data: null,
      loading: false,
      success: true,
      error: false,
    },
  })),
  on(admitPatientFailure, (state) => ({
    ...state,
    admission: {
      data: null,
      loading: false,
      success: false,
      error: true,
    },
  })),
  on(takePayment, (state, { payment }) => ({
    ...state,
    payment: {
      data: payment,
      loading: true,
      success: false,
      error: false,
    },
  })),
  on(takePaymentSuccess, (state) => ({
    ...state,
    payment: {
      data: null,
      loading: false,
      success: true,
      error: false,
    },
  })),
  on(takePaymentFailure, (state) => ({
    ...state,
    payment: {
      data: null,
      loading: false,
      success: false,
      error: true,
    },
  })),
  on(getMerchandise, (state) => ({
    ...state,
    merchandise: {
      data: null,
      loading: true,
      success: false,
      error: false,
    },
  })),
  on(getMerchandiseSuccess, (state, { merchandise }) => {
    return {
      ...state,
      merchandise: {
        data: merchandise,
        loading: false,
        success: true,
        error: false,
      },
    };
  }),
  on(getMerchandiseFailure, (state, _) => ({
    ...state,
    merchandise: {
      data: null,
      loading: false,
      success: false,
      error: true,
    },
  })),
);

export interface ReceptionState {
  dashboard: Wrapper<ReceptionDashboard>;
  searchPeopleResults: Wrapper<SearchPeopleResults>;
  recentPeopleResults: Wrapper<RecentPeopleResults>;
  firstTimeAdmissions: Wrapper<FirstTimePatientAdmissions>;
  firstTimePayments: Wrapper<FirstTimeReceptionPayments>;
  admission: Wrapper<AdmitPatientCommand>;
  payment: Wrapper<TakePaymentCommand>;
  merchandise: Wrapper<MerchandiseCategory[]>;
}

export interface Wrapper<T> {
  data: T | null;
  loading: boolean;
  success: boolean;
  error: boolean;
}

export interface ReceptionDashboard {
  admissions: ReceptionDashboardAdmissions;
  payments: ReceptionDashboardPayments;
}

export interface ReceptionDashboardAdmissions {
  total: number;
  results: ReceptionDashboardAdmission[];
}

export interface ReceptionDashboardAdmission {
  entity: ReceptionDashboardAdmissionEntity;
  references: {
    entity: Person;
  }[];
}

export interface ReceptionDashboardAdmissionEntity {
  id: number;
  created_at: string;
  c_id_number: string;
  c_animal: string[];
  c_specific_animal: string | null;
  c_alternative_address: string | null;
  c_animal_found_at_different_address: ('Yes' | 'No')[];
  c_reason_for_admission: string[];
  c_arrival_cage_pod: string[];
  c_rescue: boolean;
}

export interface ReceptionDashboardPayments {
  total: number;
  results: ReceptionDashboardPayment[];
}

export interface ReceptionDashboardPayment {
  entity: ReceptionDashboardPaymentEntity;
  references: {
    entity: Person;
  }[];
}

export interface ReceptionDashboardPaymentEntity {
  id: number;
  created_at: string;
  c_payment_date: string;
  c_payment_method: string[];
  c_donation_amount: Currency | null;
  c_merchandise_amount: Currency | null;
  c_txn_number: string | null;
  c_merchandise_list_items_or_supplement_purchased: string | null;
}

export interface Person {
  id: number;
  name: {
    full: string;
    last: string;
    first: string;
    prefix: string;
  };
  emails: {
    email: string;
    is_primary: boolean;
  }[];
  phone_numbers: {
    number: string;
    is_primary: boolean;
  }[];
  address: {
    address_line_one: string;
    address_line_two: string;
    address_line_three: string;
    city: string;
    region: string;
    country: string;
    postal_code: string;
    is_primary: boolean;
  }[];
}

export interface Currency {
  value: number;
  currency: string;
  base_value: number;
}

export interface SearchPeopleResults {
  total: number;
  results: SearchPeopleResult[];
}

export interface RecentPeopleResults {
  total: number;
  results: RecentPeopleResult[];
}

export function isRescuer(person: SearchPeopleResultEntity) {
  if (!person.volunteer_roles) return false;
  return person.volunteer_roles.indexOf('Rescuer') !== -1;
}

export interface MerchandiseCategory {
  id: number;
  wooCommerceCategoryId: number;
  name: string;
  imageUrl: string;
  merchandiseItems: MerchandiseItem[];
}

export interface MerchandiseItem {
  id: number;
  wooCommerceProductId: number;
  name: string;
  imageUrl: string;
  price: number;
}

export interface RecentPeopleResult {
  entity: SearchPeopleResultEntity;
  admissions: ReceptionDashboardAdmissionEntity[];
  payments: ReceptionDashboardPaymentEntity[];
}

export interface SearchPeopleResult {
  entity: SearchPeopleResultEntity;
}

export interface SearchPeopleResultEntity extends Person {
  volunteer_roles?: string[] | null;
}

export interface FirstTimePatientAdmissions {
  total: number;
  results: FirstTimePatientAdmission[];
}

export interface FirstTimePatientAdmission {
  entity: {
    id: number;
    created_at: string;
  };
  references: {
    entity: Person;
  }[];
}

export interface FirstTimeReceptionPayments {
  total: number;
  results: FirstTimeReceptionPayment[];
}

export interface FirstTimeReceptionPayment {
  entity: {
    id: number;
    created_at: string;
  };
  references: {
    entity: Person;
  }[];
}

export interface AdmitPatientCommand {
  hasVisitedBefore: boolean;
  firstTimeAdmissionId: number | null;
  personId: number | null;
  species: string;
  reasons: string[];
  foundAt: AdmitPatientFoundAt;
  foundElsewhere: string | null;
  isRescue: boolean;
  rescueName: string | null;
  rescueNumber: string | null;
  rescueLocation: string | null;
  initialLocation: string;
  count: number;
}

export enum AdmitPatientFoundAt {
  Home = 1,
  Elsewhere = 2,
}

export interface TakePaymentCommand {
  hasVisitedBefore: boolean;
  firstTimePaymentId: number | null;
  personId: number;
  merchandise: {
    id: number;
    quantity: number;
  }[];
  payments: {
    paymentMethod: 'Cash' | 'Card';
    value: number;
    receiptNumber: number | null;
  }[];
}

export const initialReceptionState: ReceptionState = {
  dashboard: {
    data: null,
    loading: false,
    success: false,
    error: false,
  },
  merchandise: {
    data: null,
    loading: false,
    success: false,
    error: false,
  },
  searchPeopleResults: {
    data: null,
    loading: false,
    success: false,
    error: false,
  },
  recentPeopleResults: {
    data: null,
    loading: false,
    success: false,
    error: false,
  },
  firstTimeAdmissions: {
    data: null,
    loading: false,
    success: false,
    error: false,
  },
  firstTimePayments: {
    data: null,
    loading: false,
    success: false,
    error: false,
  },
  admission: {
    data: null,
    loading: false,
    success: false,
    error: false,
  },
  payment: {
    data: null,
    loading: false,
    success: false,
    error: false,
  },
};

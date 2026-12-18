import { computed, Service, signal } from '@angular/core';

import { AuthFormType } from '@app/auth/auth-form/auth-form.type';
import { UserDto } from '../../user/user-dto.type';

export type Store = {
  formAuth: AuthFormType;
  accesToken: string;
  userLogged: UserDto | null;
  userProfile: UserDto | null;
};

@Service()
export class StoreService {
  // STATE
  ////

  private readonly _store = signal<Store>({
    formAuth: '',
    accesToken: '',
    userLogged: null,
    userProfile: null,
  });

  readonly state = computed(() => this._store());

  setState<K extends keyof Store>(key: K, value: Store[K]) {
    this._store.update((s) => ({ ...s, [key]: value }));
  }

  resetAll() {
    this.setState('accesToken', '');
    this.setState('userLogged', null);
    this.setState('userProfile', null);
    this.setState('formAuth', '');
  }
}

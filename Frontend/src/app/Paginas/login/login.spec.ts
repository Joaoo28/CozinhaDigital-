
import { TestBed } from '@angular/core/testing';
import { Login } from './login';
import { AuthenticationService } from '../../services/authentication.service';
import { Router, provideRouter } from '@angular/router';
import { ChangeDetectorRef } from '@angular/core';
import { of, throwError } from 'rxjs';
import { vi, describe, it, expect, beforeEach } from 'vitest';

describe('Login', () => {
  let authenticationService: {
    login: ReturnType<typeof vi.fn>;
  };

  let router: Router;

  beforeEach(async () => {
    authenticationService = {
      login: vi.fn()
    };

    await TestBed.configureTestingModule({
      imports: [Login],
      providers: [
        {
          provide: AuthenticationService,
          useValue: authenticationService
        },
        provideRouter([]),
        {
          provide: ChangeDetectorRef,
          useValue: {
            markForCheck: vi.fn()
          }
        }
      ]
    }).compileComponents();

    router = TestBed.inject(Router);
    vi.spyOn(router, 'navigate').mockResolvedValue(true);
  });

  it('Deve criar o componente', () => {
    const fixture = TestBed.createComponent(Login);

    expect(fixture.componentInstance).toBeTruthy();
  });

  it('Deve rejeitar email vazio', () => {
    const component = TestBed.createComponent(Login).componentInstance;

    component.email = '';
    component.password = 'password123';
    component.entrar();

    expect(component.erro).toBe('O email é obrigatório.');
    expect(authenticationService.login).not.toHaveBeenCalled();
  });

  it('Deve rejeitar email inválido', () => {
    const component = TestBed.createComponent(Login).componentInstance;

    component.email = 'email-invalido';
    component.password = 'password123';
    component.entrar();

    expect(component.erro).toBe('Introduz um endereço de email válido.');
    expect(authenticationService.login).not.toHaveBeenCalled();
  });

  it('Deve rejeitar palavra-passe vazia', () => {
    const component = TestBed.createComponent(Login).componentInstance;

    component.email = 'teste@exemplo.com';
    component.password = '';
    component.entrar();

    expect(component.erro).toBe('A palavra-passe é obrigatória.');
    expect(authenticationService.login).not.toHaveBeenCalled();
  });

  it('Deve iniciar sessão com sucesso', () => {
    const component = TestBed.createComponent(Login).componentInstance;

    authenticationService.login.mockReturnValue(of({}));

    component.email = ' teste@exemplo.com ';
    component.password = 'password123';
    component.entrar();

    expect(authenticationService.login).toHaveBeenCalledWith(
      'teste@exemplo.com',
      'password123'
    );
    expect(router.navigate).toHaveBeenCalledWith(['/']);
    expect(component.carregando).toBe(false);
  });

  it('Deve apresentar mensagem quando o login falha', () => {
    const component = TestBed.createComponent(Login).componentInstance;

    authenticationService.login.mockReturnValue(
      throwError(() => ({
        error: {
          mensagem: 'Credenciais inválidas.'
        }
      }))
    );

    component.email = 'teste@exemplo.com';
    component.password = 'password123';
    component.entrar();

    expect(component.erro).toBe('Credenciais inválidas.');
    expect(component.carregando).toBe(false);
    expect(router.navigate).not.toHaveBeenCalled();
  });

  it('Não deve enviar pedidos enquanto já está a carregar', () => {
    const component = TestBed.createComponent(Login).componentInstance;

    component.email = 'teste@exemplo.com';
    component.password = 'password123';
    component.carregando = true;
    component.entrar();

    expect(authenticationService.login).not.toHaveBeenCalled();
  });
});


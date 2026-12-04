
import { describe, it, expect, vi, beforeEach } from 'vitest';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { of, throwError } from 'rxjs';
import { Registo } from './registo';
import { AuthenticationService } from '../../services/authentication.service';
import { ChangeDetectorRef } from '@angular/core';
import { NgForm } from '@angular/forms';

describe('Registo', () => {
  let fixture: ComponentFixture<Registo>;
  let component: Registo;
  let authenticationService: {
    registar: ReturnType<typeof vi.fn>;
  };

  let form: NgForm;

  beforeEach(async () => {
    authenticationService = {
      registar: vi.fn()
    };

    await TestBed.configureTestingModule({
      imports: [Registo],
      providers: [
        {
          provide: AuthenticationService,
          useValue: authenticationService
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(Registo);
    component = fixture.componentInstance;

    form = {
      resetForm: vi.fn()
    } as unknown as NgForm;

    fixture.detectChanges();
  });

  it('Deve criar o componente', () => {
    expect(component).toBeTruthy();
  });

  it('Deve rejeitar um nome com menos de 2 caracteres', () => {
    component.nome = 'A';
    component.email = 'teste@email.com';
    component.password = 'Teste12345';

    component.registar(form);

    expect(component.erro).toBe(
      'O nome deve ter pelo menos 2 caracteres.'
    );

    expect(authenticationService.registar).not.toHaveBeenCalled();
  });

  it('Deve rejeitar um email inválido', () => {
    component.nome = 'Maria';
    component.email = 'emailinvalido';
    component.password = 'Teste12345';

    component.registar(form);

    expect(component.erro).toBe(
      'Introduz um endereço de email válido.'
    );

    expect(authenticationService.registar).not.toHaveBeenCalled();
  });

  it('Deve rejeitar uma palavra-passe com menos de 8 caracteres', () => {
    component.nome = 'Maria';
    component.email = 'teste@email.com';
    component.password = '123';

    component.registar(form);

    expect(component.erro).toBe(
      'A palavra-passe deve ter pelo menos 8 caracteres.'
    );

    expect(authenticationService.registar).not.toHaveBeenCalled();
  });

  it('Deve registar uma conta com dados válidos', () => {
    authenticationService.registar.mockReturnValue(of({}));

    component.nome = ' Maria ';
    component.email = ' teste@email.com ';
    component.password = 'Teste12345';

    component.registar(form);

    expect(authenticationService.registar).toHaveBeenCalledWith(
      'Maria',
      'teste@email.com',
      'Teste12345'
    );

    expect(component.sucesso).toBe(
      'Conta criada com sucesso! Já podes iniciar sessão.'
    );

    expect(component.nome).toBe('');
    expect(component.email).toBe('');
    expect(component.password).toBe('');
    expect(component.carregando).toBe(false);
    expect(form.resetForm).toHaveBeenCalled();
  });

  it('Deve apresentar erro quando o registo falha', () => {
    authenticationService.registar.mockReturnValue(
      throwError(() => ({
        error: {
          mensagem: 'Email já registado.'
        }
      }))
    );

    component.nome = 'Maria';
    component.email = 'teste@email.com';
    component.password = 'Teste12345';

    component.registar(form);

    expect(component.erro).toBe('Email já registado.');
    expect(component.carregando).toBe(false);
  });

  it('Não deve enviar pedidos duplicados enquanto está a carregar', () => {
    component.nome = 'Maria';
    component.email = 'teste@email.com';
    component.password = 'Teste12345';
    component.carregando = true;

    component.registar(form);

    expect(authenticationService.registar).not.toHaveBeenCalled();
  });
});

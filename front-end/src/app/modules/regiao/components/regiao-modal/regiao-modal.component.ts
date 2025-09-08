import { Component, OnInit } from '@angular/core';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';
import { FormArray, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { CidadeService } from 'src/app/services/cidade.service';
import { Cidade, Regiao } from 'src/app/models/regiao.model';


@Component({
  selector: 'app-regiao-modal',
  templateUrl: './regiao-modal.component.html',
  styleUrls: ['./regiao-modal.component.scss']
})
export class RegiaoModalComponent implements OnInit {
  regiao: Regiao = { id: undefined, nome: '', ativo: true, cidades: [] };
  todasCidades: Cidade[] = [];
  isEdit = false;
  regiaoForm: FormGroup;
  submitted = false;

  constructor(
    public activeModal: NgbActiveModal,
    private fb: FormBuilder,
    private cidadeService: CidadeService
  ) {
    this.regiaoForm = this.createForm();
  }

  ngOnInit() {
    this.carregarCidades();
    this.preencherForm();
  }

  private createForm(): FormGroup {
    return this.fb.group({
      id: [null],
      nome: ['', Validators.required],
      ativo: [true],
      cidades: this.fb.array([], Validators.required)
    });
  }

  private preencherForm(): void {
    if (this.regiao) {
      this.regiaoForm.patchValue({
        id: this.regiao.id,
        nome: this.regiao.nome,
        ativo: this.regiao.ativo !== undefined ? this.regiao.ativo : true
      });

      // Limpa o array de cidades existente
      while (this.cidadesFormArray.length !== 0) {
        this.cidadesFormArray.removeAt(0);
      }

      // Adiciona as cidades ao form
      if (this.regiao.cidades && this.regiao.cidades.length > 0) {
        this.regiao.cidades.forEach(cidade => {
          this.addCidade(cidade.cidadeId);
        });
      } else {
        // Adiciona um campo vazio para nova região
        this.addCidade();
      }
    }
  }

  private carregarCidades(): void {
    this.cidadeService.getCidades().subscribe({
      next: (cidades) => {
        this.todasCidades = cidades;
      },
      error: (err) => {
        console.error('Erro ao carregar cidades:', err);
      }
    });
  }

  get cidadesFormArray(): FormArray {
    return this.regiaoForm.get('cidades') as FormArray;
  }

  addCidade(cidadeId?: string): void {
    this.cidadesFormArray.push(this.fb.control(cidadeId || '', Validators.required));
  }

  removeCidade(index: number): void {
    if (this.cidadesFormArray.length > 1) {
      this.cidadesFormArray.removeAt(index);
    }
  }

  getCidadeNome(cidadeId: string): string {
    const cidade = this.todasCidades.find(c => c.id === cidadeId);
    return cidade ? `${cidade.nome} - ${cidade.uf}` : 'Cidade não encontrada';
  }

  onSubmit(): void {
    this.submitted = true;

    if (this.regiaoForm.valid) {
      const formValue = this.regiaoForm.value;
      
      const regiaoData: Regiao = {
        id: formValue.id,
        nome: formValue.nome,
        ativo: formValue.ativo,
        cidades: formValue.cidades.map((cidadeId: string) => ({
          cidadeId: cidadeId,
          regiaoId: formValue.id
        }))
      };

      this.activeModal.close(regiaoData);
    }
  }

  onCancel(): void {
    this.activeModal.dismiss();
  }
}
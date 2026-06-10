using CentralSoftware.Domain.ENUM;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CentralSoftware.Domain.Entidades
{
    [Table("Softwares", Schema = "dbo")]
    public class Software
    {
        public Guid Id { get; private set; }
        public string? Nome { get; private set; }
        public Status StatusAtual { get; private set; }
        public DateTime DataCriacao { get; private set; }
        public DateTime? UltimaAtualizacao { get; private set; }
        public DateTime? DataDesativacao { get; private set; }


        public List<VersaoSoftware> VersaoSoftwares { get; private set; } = new();

        public Software() { }

        public static Software NovoSoftware(string nome)
        {
            if (string.IsNullOrEmpty(nome))
            {
                throw new ArgumentException("O nome é obrigatorio.");
            }
            else if (nome.Length < 5)
            {
                throw new ArgumentException("O nome do software deve conter pelo menos 5 caracteres.");
            }
            var software = new Software
            {
                Id = Guid.NewGuid(),
                Nome = nome,
                StatusAtual = Status.Ativo,
                DataCriacao = DateTime.UtcNow,
                UltimaAtualizacao = DateTime.UtcNow
            };

            var versaoInicial = VersaoSoftware.CriarNovaVersao(software.Id, "1.0.0");

            software.VersaoSoftwares.Add(versaoInicial);

            return software;
        }
        public void AtualizarSoftware(string nome)
        {
            if (StatusAtual == Status.Depreciado)
            {
                throw new ArgumentException("Não é possivel modificar Softwares desativados");
            }
            else if (string.IsNullOrEmpty(nome) || nome.Length < 5 )
            {
                throw new ArgumentException("Há problema no nome, porfavor verifique o mesmo!");
            }
            Nome = nome;
            UltimaAtualizacao = DateTime.UtcNow;
        }
        public void DesativarSoftware()
        {
            if (StatusAtual == Status.Depreciado)
            {
                throw new ArgumentException("O software já está desativado.");
            }
            foreach (var versao in VersaoSoftwares)
            {
                if(versao.Situacao == Status.Ativo)
                    versao.DesativarVersao();
            }

            StatusAtual = Status.Depreciado;
            DataDesativacao = DateTime.UtcNow;
        }
        public VersaoSoftware AdicionaVersao(string adicionaVersao)
        {
            if (StatusAtual == Status.Depreciado)
                throw new InvalidOperationException("Não é possível adicionar versão a software desativado.");

            if (string.IsNullOrWhiteSpace(adicionaVersao))
                throw new ArgumentException("Número de versão inválido.");

            var versoesAtivas = VersaoSoftwares.Where(v => v.Situacao == Status.Ativo).ToList();

            foreach (var versoes in versoesAtivas)
                versoes.DesativarVersao();

            var versao = VersaoSoftware.CriarNovaVersao(this.Id, adicionaVersao);
            VersaoSoftwares.Add(versao);
            return versao;
        }
    }
};

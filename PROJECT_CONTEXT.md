# Project Context

## Purpose

This project aims to estimate the time required to achieve a complex objective in a game context (e.g. Star Citizen Idris P via Wikelo).

Some objectives require collecting many items with uncertain acquisition times.

The goal of this project is to:

- estimate how long it takes to reach an objective
- understand if the objective is realistically achievable
- identify which items take the most time
- support decision making:
    - continue
    - optimize farming strategy
    - abandon objective

## Approach

The project models:

- a goal composed of required items
- each item has a strategy to be obtained
- each strategy has a time cost

The first version is deterministic and simple.

Later versions may include:
- randomness
- Monte Carlo simulations
- probability of success before a deadline

## Important constraint

The model must stay simple and understandable.

The purpose is not to build a generic framework, but a clear and useful decision tool.

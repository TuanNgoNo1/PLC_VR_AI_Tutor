using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public sealed class VRWiringSocket : XRSimpleInteractable
{
    CircuitManager circuit;
    SocketPoint socket;

    public void Bind(CircuitManager owner, SocketPoint point, XRInteractionManager manager)
    {
        circuit = owner;
        socket = point;
        interactionManager = manager;
    }

    public override bool IsHoverableBy(IXRHoverInteractor interactor) =>
        circuit != null && circuit.CanPointAtWiringSocket(socket) && base.IsHoverableBy(interactor);

    public override bool IsSelectableBy(IXRSelectInteractor interactor) =>
        circuit != null && circuit.CanPointAtWiringSocket(socket) &&
        (!(interactor is XRRayInteractor ray) || !ray.TryGetCurrentUIRaycastResult(out var hit) ||
         (ray.TryGetCurrent3DRaycastHit(out var hit3D) && hit3D.distance < hit.distance)) &&
        base.IsSelectableBy(interactor);

    protected override void OnHoverEntered(HoverEnterEventArgs args)
    {
        base.OnHoverEntered(args);
        socket.SetXRHover(true);
    }

    protected override void OnHoverExited(HoverExitEventArgs args)
    {
        base.OnHoverExited(args);
        if (!isHovered) socket.SetXRHover(false);
    }

    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);
        int connectionSequence = circuit.ConnectionSequence;
        circuit.HandleSocketClicked(socket);
        socket.SetXRPressed();
        if (args.interactorObject is XRBaseInputInteractor input)
        {
            bool connected = circuit.ConnectionSequence != connectionSequence;
            input.SendHapticImpulse(connected ? 0.7f : 0.28f, connected ? 0.14f : 0.045f);
        }
    }
}
